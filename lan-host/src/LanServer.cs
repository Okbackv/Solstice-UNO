using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

namespace SolsticeLanHost
{
    /// <summary>One connected browser: either the host or a guest.</summary>
    sealed class WsClient
    {
        public string PeerId;
        public string Name = "";
        public string AppVersion = "";
        public bool IsHost;
        public string Room = "";
        public readonly TcpClient Tcp;
        public readonly NetworkStream Stream;
        public readonly object SendLock = new object();
        public volatile bool Closed;
        public readonly string Remote;

        public WsClient(TcpClient tcp, NetworkStream stream)
        {
            Tcp = tcp;
            Stream = stream;
            Remote = SafeRemote(tcp);
        }

        static string SafeRemote(TcpClient tcp)
        {
            try { return tcp.Client.RemoteEndPoint.ToString(); }
            catch { return "?"; }
        }

        public void Close()
        {
            if (Closed) return;
            Closed = true;
            try { Stream.Close(); } catch { }
            try { Tcp.Close(); } catch { }
        }
    }

    /// <summary>
    /// A dependency-free (aside from .NET Framework) LAN server:
    ///  - serves the imported HTML at / and /index.html
    ///  - exposes /api/config and /api/health
    ///  - performs RFC 6455 WebSocket handshakes and frame handling on raw TCP
    ///  - relays JSON messages for one host room (the host browser is the game authority)
    /// </summary>
    sealed class LanServer
    {
        const int MaxHeaderBytes = 16384;
        const int MaxMessageBytes = 131072;
        const int MaxGuests = 3;
        const string WsGuid = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

        readonly TcpListener _listener;
        Thread _acceptThread;
        volatile bool _running;
        readonly byte[] _html;
        readonly string _htmlName;
        readonly int _port;
        readonly string _roomCode;
        readonly string _configuredPublicUrl;
        string _detectedPublicUrl = "";
        readonly JavaScriptSerializer _json = new JavaScriptSerializer();
        readonly object _sync = new object();
        WsClient _host;
        readonly List<WsClient> _guests = new List<WsClient>();
        readonly List<WsClient> _all = new List<WsClient>();
        readonly List<string> _lanUrls = new List<string>();
        readonly object _logLock = new object();
        readonly DateTime _startedAt = DateTime.Now;

        public string LogFile;
        public Action<string> OnLog;
        public readonly string RoomCode;
        public int Port { get { return _port; } }
        public string HtmlName { get { return _htmlName; } }
        public DateTime StartedAt { get { return _startedAt; } }

        public LanServer(byte[] html, string htmlName, int port, string roomCode)
            : this(html, htmlName, port, roomCode, null)
        {
        }

        public LanServer(byte[] html, string htmlName, int port, string roomCode, string publicUrl)
        {
            if (html == null || html.Length == 0) throw new ArgumentException("The imported HTML file is empty.");
            if (port < 1024 || port > 65535) throw new ArgumentException("Port must be between 1024 and 65535.");
            _html = html;
            _htmlName = htmlName ?? "Solstice UNO v1.12.1.html";
            _port = port;
            _roomCode = NormalizeRoom(roomCode);
            RoomCode = _roomCode;
            string normalizedPublicUrl;
            if (!string.IsNullOrWhiteSpace(publicUrl))
            {
                if (!TryNormalizePublicUrl(publicUrl, out normalizedPublicUrl))
                    throw new ArgumentException("Public URL must be an http:// or https:// address with a host and no path, query or fragment.");
                _configuredPublicUrl = normalizedPublicUrl;
            }
            _listener = new TcpListener(IPAddress.Any, port);
            DiscoverLanUrls();
        }

        public static string NormalizeRoom(string raw)
        {
            string s = (raw ?? "").Trim().ToUpperInvariant();
            if (s.Length >= 3 && s.Length <= 8)
            {
                bool ok = true;
                foreach (char ch in s) if (!((ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9'))) { ok = false; break; }
                if (ok) return s;
            }
            return GenerateRoomCode();
        }

        public static string GenerateRoomCode()
        {
            const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            byte[] bytes = new byte[4];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider()) rng.GetBytes(bytes);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++) sb.Append(alphabet[bytes[i] % alphabet.Length]);
            return sb.ToString();
        }

        public string[] LocalUrls
        {
            get
            {
                string[] list = new string[_lanUrls.Count + 1];
                for (int i = 0; i < _lanUrls.Count; i++) list[i] = _lanUrls[i];
                list[_lanUrls.Count] = "http://127.0.0.1:" + _port + "/";
                return list;
            }
        }

        public string[] LanUrls
        {
            get { lock (_logLock) return _lanUrls.ToArray(); }
        }

        public string PrimaryLanUrl
        {
            get
            {
                lock (_logLock)
                {
                    if (_lanUrls.Count > 0) return _lanUrls[0];
                }
                return "http://127.0.0.1:" + _port + "/";
            }
        }

        /// <summary>The public/tunnel entry point learned from a forwarded request or supplied by the user.</summary>
        public string PublicUrl
        {
            get
            {
                lock (_logLock)
                {
                    if (!string.IsNullOrEmpty(_configuredPublicUrl)) return _configuredPublicUrl;
                    return _detectedPublicUrl;
                }
            }
        }

        /// <summary>Best page URL to share: public/tunnel address when known, otherwise the primary LAN URL.</summary>
        public string PrimaryShareUrl
        {
            get
            {
                string publicUrl = PublicUrl;
                return string.IsNullOrEmpty(publicUrl) ? PrimaryLanUrl : publicUrl;
            }
        }

        public static bool TryNormalizePublicUrl(string raw, out string normalized)
        {
            normalized = null;
            string value = (raw ?? "").Trim();
            if (value.Length == 0) return false;
            Uri uri;
            if (!Uri.TryCreate(value, UriKind.Absolute, out uri)) return false;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return false;
            if (string.IsNullOrEmpty(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo)) return false;
            if (uri.AbsolutePath != "/" || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment)) return false;
            normalized = uri.Scheme + "://" + uri.Authority + "/";
            return true;
        }

        static bool TryBuildOrigin(string scheme, string hostHeader, out string origin)
        {
            origin = null;
            scheme = (scheme ?? "http").Trim().ToLowerInvariant();
            if (scheme != "http" && scheme != "https") return false;
            string host = (hostHeader ?? "").Trim();
            int comma = host.IndexOf(',');
            if (comma >= 0) host = host.Substring(0, comma).Trim();
            if (host.Length == 0 || host.Length > 255) return false;
            for (int i = 0; i < host.Length; i++)
            {
                char c = host[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '-' || c == '_' || c == ':' || c == '[' || c == ']';
                if (!ok) return false;
            }
            Uri uri;
            if (!Uri.TryCreate(scheme + "://" + host + "/", UriKind.Absolute, out uri)) return false;
            if (uri.AbsolutePath != "/" || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment)) return false;
            origin = uri.Scheme + "://" + uri.Authority + "/";
            return true;
        }

        string RequestOrigin(Dictionary<string, string> headers)
        {
            string host;
            if (headers == null || !headers.TryGetValue("x-forwarded-host", out host) || string.IsNullOrWhiteSpace(host))
            {
                if (headers == null || !headers.TryGetValue("host", out host)) host = "";
            }
            string proto = "http";
            string forwardedProto;
            if (headers != null && headers.TryGetValue("x-forwarded-proto", out forwardedProto) && !string.IsNullOrWhiteSpace(forwardedProto))
            {
                string candidate = forwardedProto.Split(',')[0].Trim().ToLowerInvariant();
                if (candidate == "http" || candidate == "https") proto = candidate;
            }
            else
            {
                string forwarded;
                if (headers != null && headers.TryGetValue("forwarded", out forwarded))
                {
                    string first = (forwarded ?? "").Split(',')[0];
                    foreach (string part in first.Split(';'))
                    {
                        string piece = part.Trim();
                        if (piece.StartsWith("proto=", StringComparison.OrdinalIgnoreCase))
                        {
                            string candidate = piece.Substring(6).Trim().Trim('"').ToLowerInvariant();
                            if (candidate == "http" || candidate == "https") proto = candidate;
                            break;
                        }
                    }
                }
                else
                {
                    string ssl;
                    if (headers != null && headers.TryGetValue("x-forwarded-ssl", out ssl) && ssl.Trim().Equals("on", StringComparison.OrdinalIgnoreCase)) proto = "https";
                }
            }
            string origin;
            if (TryBuildOrigin(proto, host, out origin)) return origin;
            return "http://127.0.0.1:" + _port + "/";
        }

        static bool IsPublicOrigin(string origin)
        {
            Uri uri;
            if (!Uri.TryCreate(origin, UriKind.Absolute, out uri)) return false;
            string host = (uri.Host ?? "").ToLowerInvariant().TrimEnd('.');
            if (host.Length == 0) return false;
            if (host == "localhost" || host.EndsWith(".localhost") || host.EndsWith(".local")) return false;
            IPAddress ip;
            if (IPAddress.TryParse(host, out ip))
            {
                if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
                if (IPAddress.IsLoopback(ip)) return false;
                byte[] b = ip.GetAddressBytes();
                if (b.Length == 4)
                {
                    if (b[0] == 10 || b[0] == 127) return false;
                    if (b[0] == 169 && b[1] == 254) return false;
                    if (b[0] == 172 && b[1] >= 16 && b[1] <= 31) return false;
                    if (b[0] == 192 && b[1] == 168) return false;
                    if (b[0] == 100 && b[1] >= 64 && b[1] <= 127) return false;
                }
                return true;
            }
            return host.IndexOf('.') >= 0;
        }

        void ObserveRequest(Dictionary<string, string> headers)
        {
            string origin = RequestOrigin(headers);
            string normalized;
            if (!IsPublicOrigin(origin) || !TryNormalizePublicUrl(origin, out normalized)) return;
            bool changed = false;
            lock (_logLock)
            {
                if (string.IsNullOrEmpty(_configuredPublicUrl) && !string.Equals(_detectedPublicUrl, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    _detectedPublicUrl = normalized;
                    changed = true;
                }
            }
            if (changed) Log(HostLoc.F("已识别转发地址: {0}", normalized));
        }

        static string ToWebSocketUrl(string httpUrl)
        {
            string value = (httpUrl ?? "").Trim().TrimEnd('/');
            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                return "ws://" + value.Substring(7) + "/ws";
            if (value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return "wss://" + value.Substring(8) + "/ws";
            return value;
        }

        /// <summary>WebSocket endpoints for the "连接地址" field shown when joining a room manually.</summary>
        public string[] LocalWsUrls
        {
            get
            {
                string[] http = LocalUrls;
                string[] list = new string[http.Length];
                for (int i = 0; i < http.Length; i++) list[i] = ToWebSocketUrl(http[i]);
                return list;
            }
        }

        /// <summary>Everything the share card can copy: page URLs first, then ws:// join URLs.</summary>
        public string[] CopyableUrls
        {
            get
            {
                List<string> list = new List<string>();
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string[] http = LocalUrls;
                string[] candidates = new string[http.Length + 1];
                candidates[0] = PrimaryShareUrl;
                for (int i = 0; i < http.Length; i++) candidates[i + 1] = http[i];
                foreach (string page in candidates)
                {
                    if (string.IsNullOrEmpty(page)) continue;
                    if (seen.Add(page)) list.Add(page);
                    string ws = ToWebSocketUrl(page);
                    if (!string.IsNullOrEmpty(ws) && seen.Add(ws)) list.Add(ws);
                }
                return list.ToArray();
            }
        }

        public string PrimaryWsUrl
        {
            get { return ToWebSocketUrl(PrimaryShareUrl); }
        }

        void DiscoverLanUrls()
        {
            try
            {
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                    IPInterfaceProperties props;
                    try { props = ni.GetIPProperties(); }
                    catch { continue; }
                    foreach (UnicastIPAddressInformation ua in props.UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        string ip = ua.Address.ToString();
                        if (ip.StartsWith("127.") || ip.StartsWith("169.254.")) continue;
                        string url = "http://" + ip + ":" + _port + "/";
                        if (seen.Add(url)) _lanUrls.Add(url);
                    }
                }
            }
            catch { /* URL discovery is best-effort; loopback still works. */ }
        }

        public void Log(string message)
        {
            string line = DateTime.Now.ToString("HH:mm:ss") + "  " + message;
            if (!string.IsNullOrEmpty(LogFile))
            {
                try { lock (_logLock) File.AppendAllText(LogFile, line + Environment.NewLine, new UTF8Encoding(false)); }
                catch { }
            }
            Action<string> cb = OnLog;
            if (cb != null)
            {
                try { cb(line); } catch { }
            }
        }

        public void Start()
        {
            if (_running) return;
            _listener.Start();
            _running = true;
            _acceptThread = new Thread(AcceptLoop);
            _acceptThread.IsBackground = true;
            _acceptThread.Name = "SolsticeLan Accept";
            _acceptThread.Start();
            Log(HostLoc.F("服务已启动 · 端口 {0} · 房间号 {1}", _port, _roomCode));
            Log(HostLoc.T("传输协议：HTTP（页面）+ WebSocket（房间消息）· TCP"));
            string[] urls = LocalUrls;
            for (int i = 0; i < urls.Length; i++) Log(HostLoc.F("访问地址: {0}", urls[i]));
            string[] wsUrls = LocalWsUrls;
            for (int i = 0; i < wsUrls.Length; i++) Log(HostLoc.F("加入对局 WS 地址: {0}", wsUrls[i]));
            string configured = PublicUrl;
            if (!string.IsNullOrEmpty(configured)) Log(HostLoc.F("当前分享地址: {0}", configured));
            Log(HostLoc.T("请在“窗口防火墙”提示中允许“专用网络”，否则同一 Wi-Fi 下的朋友可能无法连接。"));
        }

        public void Stop()
        {
            if (!_running) return;
            _running = false;
            try { _listener.Stop(); } catch { }
            List<WsClient> all;
            lock (_sync)
            {
                all = new List<WsClient>(_all);
                _all.Clear();
                _guests.Clear();
                _host = null;
            }
            foreach (WsClient c in all)
            {
                try { SendFrame(c, 0x8, new byte[0]); } catch { }
                c.Close();
            }
            Log(HostLoc.T("服务已停止。"));
        }

        void AcceptLoop()
        {
            while (_running)
            {
                TcpClient tcp = null;
                try { tcp = _listener.AcceptTcpClient(); }
                catch (SocketException) { if (!_running) break; continue; }
                catch (ObjectDisposedException) { break; }
                catch (InvalidOperationException) { break; }
                catch { if (!_running) break; continue; }
                Thread t = new Thread(delegate () { HandleConnection(tcp); });
                t.IsBackground = true;
                t.Name = "SolsticeLan Client";
                t.Start();
            }
        }

        static string ReadHeader(NetworkStream stream)
        {
            MemoryStream ms = new MemoryStream();
            byte[] one = new byte[1];
            while (ms.Length < MaxHeaderBytes)
            {
                int n;
                try { n = stream.Read(one, 0, 1); }
                catch { return null; }
                if (n <= 0) return null;
                ms.WriteByte(one[0]);
                int len = (int)ms.Length;
                if (len >= 4)
                {
                    byte[] buf = ms.GetBuffer();
                    if (buf[len - 4] == 13 && buf[len - 3] == 10 && buf[len - 2] == 13 && buf[len - 1] == 10) break;
                }
            }
            return Encoding.ASCII.GetString(ms.ToArray());
        }

        void HandleConnection(TcpClient tcp)
        {
            NetworkStream stream = null;
            try
            {
                tcp.NoDelay = true;
                tcp.ReceiveTimeout = 15000;
                tcp.SendTimeout = 8000;
                stream = tcp.GetStream();
                string header = ReadHeader(stream);
                if (header == null) { tcp.Close(); return; }
                string[] lines = header.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                if (lines.Length == 0 || lines[0].Length == 0) { tcp.Close(); return; }
                string[] first = lines[0].Split(' ');
                if (first.Length < 2) { tcp.Close(); return; }
                string method = first[0].ToUpperInvariant();
                string path = first[1];
                int q = path.IndexOf('?');
                if (q >= 0) path = path.Substring(0, q);
                Dictionary<string, string> headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 1; i < lines.Length; i++)
                {
                    int c = lines[i].IndexOf(':');
                    if (c > 0) headers[lines[i].Substring(0, c).Trim().ToLowerInvariant()] = lines[i].Substring(c + 1).Trim();
                }
                ObserveRequest(headers);
                string upgrade;
                headers.TryGetValue("upgrade", out upgrade);
                if (path == "/ws" && upgrade != null && upgrade.ToLowerInvariant() == "websocket")
                {
                    string key;
                    if (!headers.TryGetValue("sec-websocket-key", out key) || string.IsNullOrEmpty(key))
                    {
                        WriteHttp(stream, 400, "Bad Request", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Missing Sec-WebSocket-Key"), false);
                        SafeClose(tcp);
                        return;
                    }
                    DoWebSocket(tcp, stream, key);
                    return;
                }
                if (method != "GET" && method != "HEAD")
                {
                    WriteHttp(stream, 405, "Method Not Allowed", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Use GET."), false);
                    SafeClose(tcp);
                    return;
                }
                bool head = method == "HEAD";
                if (path == "/" || path == "/index.html" || path == "/index.htm")
                {
                    WriteHttp(stream, 200, "OK", "text/html; charset=utf-8", _html, head);
                }
                else if (path == "/api/config")
                {
                    WriteHttp(stream, 200, "OK", "application/json; charset=utf-8", Encoding.UTF8.GetBytes(ConfigJson(headers)), head);
                }
                else if (path == "/api/health")
                {
                    WriteHttp(stream, 200, "OK", "application/json; charset=utf-8", Encoding.UTF8.GetBytes(HealthJson()), head);
                }
                else if (path == "/favicon.ico")
                {
                    WriteHttp(stream, 204, "No Content", "image/x-icon", new byte[0], head);
                }
                else
                {
                    WriteHttp(stream, 404, "Not Found", "text/plain; charset=utf-8", Encoding.UTF8.GetBytes("Not found."), head);
                }
                SafeClose(tcp);
            }
            catch (Exception ex)
            {
                Log(HostLoc.F("HTTP 连接异常: {0}", ex.Message));
                try { if (stream != null) stream.Close(); } catch { }
                SafeClose(tcp);
            }
        }

        static void SafeClose(TcpClient tcp)
        {
            try { tcp.Close(); } catch { }
        }

        static void WriteHttp(NetworkStream stream, int status, string statusText, string contentType, byte[] body, bool headOnly)
        {
            if (body == null) body = new byte[0];
            StringBuilder sb = new StringBuilder();
            sb.Append("HTTP/1.1 ").Append(status).Append(' ').Append(statusText).Append("\r\n");
            sb.Append("Content-Type: ").Append(contentType).Append("\r\n");
            sb.Append("Content-Length: ").Append(body.Length).Append("\r\n");
            sb.Append("Cache-Control: no-store\r\n");
            sb.Append("X-Content-Type-Options: nosniff\r\n");
            sb.Append("Access-Control-Allow-Origin: *\r\n");
            sb.Append("Connection: close\r\n\r\n");
            try
            {
                byte[] head = Encoding.ASCII.GetBytes(sb.ToString());
                stream.Write(head, 0, head.Length);
                if (!headOnly && body.Length > 0) stream.Write(body, 0, body.Length);
                stream.Flush();
            }
            catch { }
        }

        string ConfigJson(Dictionary<string, string> headers)
        {
            string publicUrl = PublicUrl;
            string requestUrl = RequestOrigin(headers);
            string shareUrl = !string.IsNullOrEmpty(publicUrl) ? publicUrl : (IsPublicOrigin(requestUrl) ? requestUrl : PrimaryLanUrl);
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["ok"] = true;
            d["app"] = "solstice-lan";
            d["version"] = "1.6.2";
            d["transport"] = "HTTP + WebSocket over TCP";
            d["room"] = _roomCode;
            d["wsPath"] = "/ws";
            d["port"] = _port;
            d["lanUrl"] = shareUrl;
            d["lanUrls"] = LanUrls;
            d["publicUrl"] = publicUrl;
            d["requestUrl"] = requestUrl;
            d["wsUrl"] = ToWebSocketUrl(shareUrl);
            d["localUrl"] = "http://127.0.0.1:" + _port + "/";
            d["htmlName"] = _htmlName;
            d["htmlBytes"] = _html.Length;
            return _json.Serialize(d);
        }

        string HealthJson()
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            lock (_sync)
            {
                d["ok"] = _running;
                d["app"] = "solstice-lan";
                d["version"] = "1.6.2";
                d["transport"] = "HTTP + WebSocket over TCP";
                d["room"] = _roomCode;
                d["hostConnected"] = _host != null;
                d["hostName"] = _host != null ? _host.Name : "";
                d["guests"] = _guests.Count;
                d["htmlBytes"] = _html.Length;
                d["htmlName"] = _htmlName;
                d["port"] = _port;
                d["publicUrl"] = PublicUrl;
                d["shareUrl"] = PrimaryShareUrl;
                d["wsUrl"] = PrimaryWsUrl;
            }
            return _json.Serialize(d);
        }

        void DoWebSocket(TcpClient tcp, NetworkStream stream, string key)
        {
            string accept;
            using (SHA1 sha1 = SHA1.Create())
            {
                accept = Convert.ToBase64String(sha1.ComputeHash(Encoding.ASCII.GetBytes(key.Trim() + WsGuid)));
            }
            string response = "HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: " + accept + "\r\n\r\n";
            byte[] rb = Encoding.ASCII.GetBytes(response);
            try
            {
                stream.Write(rb, 0, rb.Length);
                stream.Flush();
            }
            catch { SafeClose(tcp); return; }

            try { tcp.ReceiveTimeout = 0; } catch { }
            WsClient client = new WsClient(tcp, stream);
            lock (_sync) { _all.Add(client); }
                Log(HostLoc.F("浏览器已连接 WebSocket · {0}", client.Remote));
            try
            {
                WsLoop(client);
            }
            catch (IOException) { /* browser closed the tab */ }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
                catch (Exception ex) { Log(HostLoc.F("WebSocket 异常: {0}", ex.Message)); }
            finally
            {
                RemoveClient(client);
                client.Close();
                Log(HostLoc.F("浏览器已断开 · {0}", client.Remote));
            }
        }

        static bool ReadExact(NetworkStream stream, byte[] buffer, int offset, int count)
        {
            int got = 0;
            while (got < count)
            {
                int n;
                try { n = stream.Read(buffer, offset + got, count - got); }
                catch { return false; }
                if (n <= 0) return false;
                got += n;
            }
            return true;
        }

        void WsLoop(WsClient client)
        {
            byte[] hdr = new byte[2];
            MemoryStream fragments = null;
            int fragmentOpcode = 0;
            while (_running && !client.Closed)
            {
                if (!ReadExact(client.Stream, hdr, 0, 2)) break;
                bool fin = (hdr[0] & 0x80) != 0;
                int opcode = hdr[0] & 0x0F;
                bool masked = (hdr[1] & 0x80) != 0;
                long length = hdr[1] & 0x7F;
                if (length == 126)
                {
                    byte[] ext = new byte[2];
                    if (!ReadExact(client.Stream, ext, 0, 2)) break;
                    length = ((long)ext[0] << 8) | ext[1];
                }
                else if (length == 127)
                {
                    byte[] ext = new byte[8];
                    if (!ReadExact(client.Stream, ext, 0, 8)) break;
                    if (ext[0] != 0 || ext[1] != 0 || ext[2] != 0 || ext[3] != 0) break;
                    length = 0;
                    for (int i = 4; i < 8; i++) length = (length << 8) | ext[i];
                }
                if (length < 0 || length > MaxMessageBytes) break;
                byte[] mask = null;
                if (masked)
                {
                    mask = new byte[4];
                    if (!ReadExact(client.Stream, mask, 0, 4)) break;
                }
                byte[] payload = new byte[(int)length];
                if (length > 0 && !ReadExact(client.Stream, payload, 0, (int)length)) break;
                if (masked)
                {
                    for (int i = 0; i < payload.Length; i++) payload[i] = (byte)(payload[i] ^ mask[i & 3]);
                }
                if (opcode == 0x8) { try { SendFrame(client, 0x8, new byte[0]); } catch { } break; }
                if (opcode == 0x9) { try { SendFrame(client, 0xA, payload); } catch { break; } continue; }
                if (opcode == 0xA) continue;
                if (opcode == 0x1 || opcode == 0x2)
                {
                    if (fin)
                    {
                        if (opcode == 0x1) HandleText(client, Encoding.UTF8.GetString(payload));
                    }
                    else
                    {
                        fragmentOpcode = opcode;
                        fragments = new MemoryStream();
                        fragments.Write(payload, 0, payload.Length);
                    }
                }
                else if (opcode == 0x0)
                {
                    if (fragments == null) break;
                    if (fragments.Length + payload.Length > MaxMessageBytes) break;
                    fragments.Write(payload, 0, payload.Length);
                    if (fin)
                    {
                        byte[] all = fragments.ToArray();
                        fragments = null;
                        if (fragmentOpcode == 0x1) HandleText(client, Encoding.UTF8.GetString(all));
                    }
                }
                else
                {
                    break;
                }
            }
        }

        void SendFrame(WsClient client, int opcode, byte[] payload)
        {
            if (client == null || client.Closed) return;
            if (payload == null) payload = new byte[0];
            lock (client.SendLock)
            {
                if (client.Closed) return;
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.WriteByte((byte)(0x80 | (opcode & 0x0F)));
                    int len = payload.Length;
                    if (len <= 125) ms.WriteByte((byte)len);
                    else if (len <= 65535)
                    {
                        ms.WriteByte(126);
                        ms.WriteByte((byte)(len >> 8));
                        ms.WriteByte((byte)(len & 255));
                    }
                    else
                    {
                        ms.WriteByte(127);
                        for (int i = 7; i >= 0; i--) ms.WriteByte((byte)(((long)len >> (8 * i)) & 255));
                    }
                    if (len > 0) ms.Write(payload, 0, len);
                    byte[] data = ms.ToArray();
                    client.Stream.Write(data, 0, data.Length);
                    client.Stream.Flush();
                }
            }
        }

        void SendJson(WsClient client, Dictionary<string, object> message)
        {
            if (client == null) return;
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(_json.Serialize(message));
                SendFrame(client, 0x1, data);
            }
            catch { client.Close(); }
        }

        void SendError(WsClient client, string code, string message)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["type"] = "error";
            d["code"] = code;
            d["message"] = message;
            SendJson(client, d);
        }

        static string Str(Dictionary<string, object> d, string key)
        {
            object v;
            return d.TryGetValue(key, out v) ? ((v as string) ?? "") : "";
        }

        static string CleanName(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "Player";
            StringBuilder sb = new StringBuilder();
            bool lastSpace = false;
            foreach (char ch in raw.Trim())
            {
                if (char.IsControl(ch)) continue;
                if (char.IsWhiteSpace(ch))
                {
                    if (!lastSpace && sb.Length > 0) sb.Append(' ');
                    lastSpace = true;
                }
                else
                {
                    sb.Append(ch);
                    lastSpace = false;
                }
                if (sb.Length >= 16) break;
            }
            string s = sb.ToString().Trim();
            return s.Length == 0 ? "Player" : s;
        }

        static string CleanVersion(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = raw.Trim();
            if (s.Length > 32) s = s.Substring(0, 32);
            return s;
        }

        static string CleanToken(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = raw.Trim();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length && sb.Length < 96; i++)
            {
                char c = s[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '-') sb.Append(c);
            }
            return sb.ToString();
        }

        static string NewPeerId(string prefix)
        {
            return prefix + "-" + Guid.NewGuid().ToString("N").Substring(0, 10);
        }

        void HandleText(WsClient client, string text)
        {
            Dictionary<string, object> msg = null;
            try { msg = _json.DeserializeObject(text) as Dictionary<string, object>; }
            catch { msg = null; }
            if (msg == null) return;
            string type = Str(msg, "type");
            if (type == "create") HandleCreate(client, msg);
            else if (type == "join") HandleJoin(client, msg);
            else if (type == "relay") HandleRelay(client, msg);
            else if (type == "ping") SendJson(client, new Dictionary<string, object> { { "type", "pong" } });
        }

        void HandleCreate(WsClient client, Dictionary<string, object> msg)
        {
            string room = Str(msg, "room").Trim().ToUpperInvariant();
            string name = CleanName(Str(msg, "name"));
            bool ok = false;
            string err = null;
            lock (_sync)
            {
                if (!_running) return;
                if (client.PeerId != null) err = "badRequest";
                else if (_host != null) err = "hostExists";
                else if (!string.Equals(room, _roomCode, StringComparison.OrdinalIgnoreCase)) err = "roomNotFound";
                else
                {
                    client.IsHost = true;
                    client.Room = _roomCode;
                    client.Name = name;
                    client.AppVersion = CleanVersion(Str(msg, "version"));
                    client.PeerId = NewPeerId("h");
                    _host = client;
                    ok = true;
                }
            }
            if (!ok)
            {
                SendError(client, err, err == "hostExists" ? "This room already has a host." : "Room is not available.");
                return;
            }
            SendJson(client, new Dictionary<string, object> { { "type", "created" }, { "room", _roomCode }, { "peerId", client.PeerId } });
            Log(HostLoc.F("房主创建房间 {0} · {1}", _roomCode, name));
        }

        void HandleJoin(WsClient client, Dictionary<string, object> msg)
        {
            string room = Str(msg, "room").Trim().ToUpperInvariant();
            string name = CleanName(Str(msg, "name"));
            string appVersion = CleanVersion(Str(msg, "version"));
            string resumeToken = CleanToken(Str(msg, "resumeToken"));
            string err = null;
            WsClient host = null;
            lock (_sync)
            {
                if (!_running) return;
                if (client.PeerId != null) err = "badRequest";
                else if (_host == null || !string.Equals(room, _roomCode, StringComparison.OrdinalIgnoreCase)) err = "roomNotFound";
                else if (_guests.Count >= MaxGuests) err = "roomFull";
                else
                {
                    client.IsHost = false;
                    client.Room = _roomCode;
                    client.Name = name;
                    client.AppVersion = appVersion;
                    client.PeerId = NewPeerId("g");
                    _guests.Add(client);
                    host = _host;
                }
            }
            if (err != null)
            {
                SendError(client, err, err == "roomFull" ? "The room is full." : "Room not found. Ask the host to create it first.");
                return;
            }
            Dictionary<string, object> joined = new Dictionary<string, object>();
            joined["type"] = "joined";
            joined["room"] = _roomCode;
            joined["peerId"] = client.PeerId;
            joined["hostPeerId"] = host.PeerId;
            joined["hostName"] = host.Name;
            joined["hostVersion"] = host.AppVersion ?? "";
            SendJson(client, joined);
            Dictionary<string, object> peer = new Dictionary<string, object>();
            peer["type"] = "peer-joined";
            peer["peerId"] = client.PeerId;
            peer["name"] = client.Name;
            peer["version"] = client.AppVersion ?? "";
            if (resumeToken.Length > 0) peer["resumeToken"] = resumeToken;
            SendJson(host, peer);
            Log(HostLoc.F("{0} 加入房间（{1}/{2} 位朋友）", name, _guests.Count, MaxGuests));
        }

        void HandleRelay(WsClient client, Dictionary<string, object> msg)
        {
            string to = Str(msg, "to");
            object innerObj;
            if (!msg.TryGetValue("message", out innerObj)) return;
            Dictionary<string, object> inner = innerObj as Dictionary<string, object>;
            if (inner == null) return;
            WsClient target = null;
            string fromId;
            lock (_sync)
            {
                fromId = client.PeerId;
                if (fromId == null) return;
                if (client.IsHost)
                {
                    for (int i = 0; i < _guests.Count; i++) if (_guests[i].PeerId == to) { target = _guests[i]; break; }
                }
                else if (_host != null && _host.PeerId == to)
                {
                    target = _host;
                }
            }
            if (target == null) return;
            Dictionary<string, object> relay = new Dictionary<string, object>();
            relay["type"] = "relay";
            relay["from"] = fromId;
            relay["message"] = inner;
            SendJson(target, relay);
        }

        void RemoveClient(WsClient client)
        {
            WsClient notifyHost = null;
            List<WsClient> closeGuests = null;
            lock (_sync)
            {
                _all.Remove(client);
                if (_host == client)
                {
                    _host = null;
                    if (_guests.Count > 0)
                    {
                        closeGuests = new List<WsClient>(_guests);
                        _guests.Clear();
                    }
                }
                else if (_guests.Remove(client))
                {
                    if (_host != null && !_host.Closed) notifyHost = _host;
                }
            }
            if (notifyHost != null)
            {
                Dictionary<string, object> left = new Dictionary<string, object>();
                left["type"] = "peer-left";
                left["peerId"] = client.PeerId;
                SendJson(notifyHost, left);
            }
            if (closeGuests != null)
            {
                foreach (WsClient g in closeGuests)
                {
                    Dictionary<string, object> closed = new Dictionary<string, object>();
                    closed["type"] = "room-closed";
                    closed["reason"] = "host-left";
                    SendJson(g, closed);
                }
            Log(HostLoc.F("房主已离开，房间关闭；已通知 {0} 位玩家。", closeGuests.Count));
            }
        }
    }
}
