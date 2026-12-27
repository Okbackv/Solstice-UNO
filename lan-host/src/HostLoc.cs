using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SolsticeLanHost
{
    /// <summary>Small dependency-free UI translator for Solstice LAN Host (zh / en / ja).</summary>
    public static class HostLoc
    {
        public static string Current = "zh";
        static readonly Dictionary<string, string> En = new Dictionary<string, string>();
        static readonly Dictionary<string, string> Ja = new Dictionary<string, string>();

        static HostLoc()
        {
            Add("Solstice LAN Host · 局域网房主", "Solstice LAN Host · LAN Room Host", "Solstice LAN Host · LAN ルームホスト");
            Add("局域网房主 · 导入 Solstice UNO 游戏 HTML、启动联机并分享地址", "LAN room host · Import the Solstice UNO HTML, start a room and share the address", "LAN ルームホスト · Solstice UNO の HTML を読み込み、対戦を開始");
            Add("导入游戏文件", "Import game file", "ゲームファイルを読み込む");
            Add("选择随游戏提供的 Solstice UNO 游戏 HTML（文件名可带版本号）；exe 校验后原样发给同一局域网的浏览器。", "Choose the supplied Solstice UNO HTML (versioned filename allowed); the exe serves it unchanged on your LAN.", "ゲーム付属の Solstice UNO HTML を選択（バージョン付きファイル名も可）。検証後、同じ LAN へそのまま配信します。");
            Add("尚未导入 · 也可将 Solstice UNO 游戏 HTML（文件名可带版本号）拖进窗口", "Not imported yet · You can also drag a Solstice UNO game HTML (versioned filename allowed) into this window", "未読み込み · Solstice UNO のゲーム HTML（バージョン付きファイル名も可）をこのウィンドウへドラッグすることもできます");
            Add("尚未导入 · 文件名须为 Solstice UNO*.html（可带版本号；旧名 Solstice UNO.html 仍兼容）", "Not imported yet · The filename must be Solstice UNO*.html (version allowed; legacy Solstice UNO.html still works)", "未読み込み · ファイル名は Solstice UNO*.html（バージョン付き可、旧名 Solstice UNO.html も対応）");
            Add("导入游戏文件…", "Import game file…", "ファイル選択…");
            Add("Solstice UNO 游戏文件 (Solstice UNO*.html)|Solstice UNO*.html|所有文件 (*.*)|*.*", "Solstice UNO game HTML (Solstice UNO*.html)|Solstice UNO*.html|All files (*.*)|*.*", "Solstice UNO ゲームファイル (Solstice UNO*.html)|Solstice UNO*.html|すべてのファイル (*.*)|*.*");
            Add("导入 Solstice UNO 游戏文件", "Import Solstice UNO game file", "Solstice UNO ゲームファイルを読み込む");
            Add("启动局域网服务", "Start LAN service", "LAN を開始");
            Add("端口默认 8765；传输协议为 HTTP + WebSocket（TCP）。防火墙询问时请允许「专用网络」。", "Default port 8765; transport is HTTP + WebSocket (TCP). If Windows Firewall asks, allow Private networks.", "ポートは 8765。HTTP + WebSocket（TCP）。ファイアウォールでは「プライベート ネットワーク」を許可してください。");
            Add("停止", "Stop", "停止");
            Add("打开房主页面", "Open host page", "ホストページを開く");
            Add("● 未启动", "● Not running", "● 停止中");
            Add("● 运行中", "● Running", "● 実行中");
            Add("● 已停止", "● Stopped", "● 停止済み");
            Add("分享给朋友", "Share with friends", "友達に共有");
            Add("朋友用同一 Wi-Fi 打开网页地址即可加入；若在大厅手动填写连接地址，请复制 WS 地址（ws://…/ws）。", "Same-Wi-Fi friends join by opening the web address. For manual entry, copy the WS address (ws://…/ws).", "同じ Wi-Fi の友達はウェブアドレスを開くだけで参加。手動入力用の WS アドレス（ws://…/ws）もコピーできます。");
            Add("网页地址和 WS 地址都要告诉朋友", "Share web + WS addresses", "ウェブと WS の両方を共有");
            Add("房间号", "Room", "ルーム");
            Add("复制网页地址", "Copy page", "URLをコピー");
            Add("复制 WS 地址", "Copy WS", "WSをコピー");
            Add("运行日志", "Activity log", "実行ログ");
            Add("可复制日志 · 关闭窗口即停止服务", "Selectable log · Closing stops the service", "ログはコピー可 · 閉じるとサービス停止");
            Add("更新公告", "What's new", "更新情報");
            Add("HTTP + WebSocket · TCP · 仅局域网通信", "HTTP + WebSocket · TCP · LAN only", "HTTP + WebSocket · TCP · LAN 通信のみ");
            Add("已复制 WS 地址 ✓", "WS copied ✓", "WS をコピーしました ✓");
            Add("已复制网页地址 ✓", "Page copied ✓", "URL をコピーしました ✓");
            Add("复制失败，请从下方清单手动复制", "Copy failed — copy manually from the list below", "コピー失敗 — 下の一覧から手動でコピーしてください");
            Add("更新公告 · Solstice LAN Host", "What's new · Solstice LAN Host", "更新情報 · Solstice LAN Host");
            Add("检查更新", "Check for updates", "アップデートを確認");
            Add("问卷调查：https://v.wjx.cn/vm/YYHQQ9v.aspx", "Survey: https://v.wjx.cn/vm/YYHQQ9v.aspx", "アンケート：https://v.wjx.cn/vm/YYHQQ9v.aspx");
            Add("关闭", "Close", "閉じる");
            Add("检查中…", "Checking…", "確認中…");
            Add("问卷调查", "Survey", "アンケート");
            Add("无法打开问卷链接：{0}", "Unable to open the survey link: {0}", "アンケートのリンクを開けません：{0}");
            Add("欢迎使用 Solstice LAN Host。先导入随游戏提供的 Solstice UNO 游戏 HTML（文件名可带版本号，如 {0}），再启动局域网服务。", "Welcome to Solstice LAN Host. Import the Solstice UNO game HTML supplied with the game (a versioned filename such as {0} is fine), then start the LAN service.", "Solstice LAN Host へようこそ。ゲーム付属の Solstice UNO ゲーム HTML（{0} などバージョン付きファイル名も可）を読み込んでから、LAN サービスを開始してください。");
            Add("请先停止局域网服务，再导入另一个 Solstice UNO 游戏 HTML。", "Please stop the LAN service before importing another Solstice UNO game HTML.", "別の Solstice UNO ゲーム HTML を読み込む前に、LAN サービスを停止してください。");
            Add("服务运行中", "Service running", "サービス実行中");
            Add("请先停止局域网服务，再更换导入的游戏文件。", "Stop the LAN service before replacing the imported game file.", "読み込み済みのゲームファイルを変更する前に、LAN サービスを停止してください。");
            Add("找不到 Solstice UNO 游戏 HTML 文件。", "The Solstice UNO game HTML file could not be found.", "Solstice UNO のゲーム HTML ファイルが見つかりません。");
            Add("文件名必须为「Solstice UNO v<版本号>.html」或旧名「Solstice UNO.html」（版本号可不同）。请选择随游戏提供的 Solstice UNO 游戏 HTML。", "The filename must be “Solstice UNO v<version>.html” or the legacy “Solstice UNO.html” (any version is allowed). Choose the Solstice UNO game HTML supplied with the game.", "ファイル名は「Solstice UNO v<バージョン>.html」または旧名「Solstice UNO.html」（バージョンは任意）である必要があります。ゲーム付属の Solstice UNO ゲーム HTML を選択してください。");
            Add("Solstice UNO 游戏 HTML 超过 12 MB，无法导入。", "This Solstice UNO game HTML is larger than 12 MB and cannot be imported.", "Solstice UNO ゲーム HTML が 12 MB を超えているため読み込めません。");
            Add("这不是可用的 Solstice UNO 游戏文件（找不到 HTML 文档标记）。", "This is not a usable Solstice UNO game file (no HTML document marker found).", "有効な Solstice UNO ゲームファイルではありません（HTML ドキュメントの目印が見つかりません）。");
            Add("已导入：{0} · {1} KB · 将原样提供给同一局域网内的浏览器", "Imported: {0} · {1} KB · served unchanged to browsers on the same LAN", "読み込み済み：{0} · {1} KB · 同じ LAN のブラウザーへそのまま配信");
            Add("已导入游戏文件：{0}（{1} 字节）", "Game file imported: {0} ({1} bytes)", "ゲームファイルを読み込みました：{0}（{1} バイト）");
            Add("导入失败：{0}", "Import failed: {0}", "読み込み失敗：{0}");
            Add("无法导入游戏文件", "Unable to import game file", "ゲームファイルを読み込めません");
            Add("请先导入游戏入口 Solstice UNO 游戏 HTML（如 {0}，旧名 Solstice UNO.html 也可）。", "Import the Solstice UNO game HTML first (for example {0}; legacy Solstice UNO.html also works).", "先に Solstice UNO ゲーム HTML を読み込んでください（{0} など。旧名 Solstice UNO.html も可）。");
            Add("还需要导入游戏文件", "Import a game file first", "ゲームファイルの読み込みが必要です");
            Add("端口 {0} 启动失败。请换一个 1024–65535 的端口，或检查是否有其他程序占用。\r\n{1}", "Could not start on port {0}. Choose another port between 1024 and 65535, or check whether another program is using it.\r\n{1}", "ポート {0} で開始できませんでした。1024–65535 の別ポートを選ぶか、ほかのプログラムが使用していないか確認してください。\r\n{1}");
            Add("启动失败：{0}", "Start failed: {0}", "開始失敗：{0}");
            Add("无法启动局域网服务", "Unable to start LAN service", "LAN サービスを開始できません");
            Add("已复制 WebSocket 加入地址：{0}", "WebSocket join address copied: {0}", "WebSocket 参加アドレスをコピーしました：{0}");
            Add("已复制网页地址：{0}", "Web address copied: {0}", "ウェブアドレスをコピーしました：{0}");
            Add("复制失败: {0}", "Copy failed: {0}", "コピー失敗：{0}");
            Add("已请求浏览器打开房主页面：{0}", "Requested the browser to open the host page: {0}", "ブラウザーでホストページを開くよう要求しました：{0}");
            Add("无法自动打开浏览器，请手动访问 {0}：{1}", "Could not open the browser automatically; visit {0} manually: {1}", "ブラウザーを自動で開けませんでした。手動で {0} にアクセスしてください：{1}");
            Add("请手动在浏览器打开：\r\n{0}", "Please open this in your browser:\r\n{0}", "ブラウザーで手動で開いてください：\r\n{0}");
            Add("界面语言已切换。", "Interface language switched.", "表示言語を切り替えました。");
            Add("SOLSTICE_UPDATE_MANIFEST_URL 不是有效的 HTTP(S) 地址。", "SOLSTICE_UPDATE_MANIFEST_URL is not a valid HTTP(S) URL.", "SOLSTICE_UPDATE_MANIFEST_URL は有効な HTTP(S) アドレスではありません。");
            Add("GitHub 返回 HTTP {0}", "GitHub returned HTTP {0}", "GitHub が HTTP {0} を返しました");
            Add("返回的版本清单格式不正确。", "The returned version manifest has an invalid format.", "返されたバージョン一覧の形式が正しくありません。");
            Add("版本清单缺少 host 信息。", "The version manifest is missing host information.", "バージョン一覧に host 情報がありません。");
            Add("当前已是最新版本（Solstice LAN Host v{0}）。", "You're up to date (Solstice LAN Host v{0}).", "最新版です（Solstice LAN Host v{0}）。");
            Add("发现新版本 Solstice LAN Host v{0}！\n\n是否打开 GitHub Releases 页面查看并下载？", "New version available: Solstice LAN Host v{0}!\n\nOpen the GitHub Releases page to view and download it?", "新しい版 Solstice LAN Host v{0} があります！\n\nGitHub Releases を開いて確認・ダウンロードしますか？");
            Add("暂时无法检查更新，请稍后再试。\n\n{0}", "Couldn't check for updates right now. Please try again later.\n\n{0}", "現在アップデートを確認できません。しばらくしてから再度お試しください。\n\n{0}");
            Add("ERROR: 文件名必须是「Solstice UNO v<版本号>.html」或旧名「Solstice UNO.html」。", "ERROR: The filename must be “Solstice UNO v<version>.html” or the legacy “Solstice UNO.html”.", "ERROR: ファイル名は「Solstice UNO v<バージョン>.html」または旧名「Solstice UNO.html」である必要があります。");
            Add("Solstice LAN Host 遇到错误：\r\n{0}", "Solstice LAN Host encountered an error:\r\n{0}", "Solstice LAN Host でエラーが発生しました：\r\n{0}");
            // LanServer logs
            Add("服务已启动 · 端口 {0} · 房间号 {1}", "Service started · port {0} · room {1}", "サービス開始 · ポート {0} · ルーム {1}");
            Add("传输协议：HTTP（页面）+ WebSocket（房间消息）· TCP", "Transport: HTTP (page) + WebSocket (room messages) · TCP", "通信方式：HTTP（ページ）+ WebSocket（ルームメッセージ）· TCP");
            Add("访问地址: {0}", "Web address: {0}", "アクセス先: {0}");
            Add("加入对局 WS 地址: {0}", "Join WebSocket address: {0}", "対戦参加用 WS アドレス: {0}");
            Add("请在“窗口防火墙”提示中允许“专用网络”，否则同一 Wi-Fi 下的朋友可能无法连接。", "Allow “Private networks” in the Windows Firewall prompt, or friends on the same Wi-Fi may not be able to connect.", "Windows ファイアウォールの確認で「プライベート ネットワーク」を許可してください。許可しないと同じ Wi-Fi の友達が接続できない場合があります。");
            Add("服务已停止。", "Service stopped.", "サービスを停止しました。");
            Add("HTTP 连接异常: {0}", "HTTP connection error: {0}", "HTTP 接続エラー: {0}");
            Add("浏览器已连接 WebSocket · {0}", "Browser connected via WebSocket · {0}", "ブラウザーが WebSocket に接続しました · {0}");
            Add("WebSocket 异常: {0}", "WebSocket error: {0}", "WebSocket エラー: {0}");
            Add("浏览器已断开 · {0}", "Browser disconnected · {0}", "ブラウザーが切断されました · {0}");
            Add("房主创建房间 {0} · {1}", "Host created room {0} · {1}", "ホストがルーム {0} を作成 · {1}");
            Add("{0} 加入房间（{1}/{2} 位朋友）", "{0} joined the room ({1}/{2} guests)", "{0} がルームに参加（友達 {1}/{2} 人）");
            Add("房主已离开，房间关闭；已通知 {0} 位玩家。", "The host left and the room closed; {0} players were notified.", "ホストが退出してルームが閉じました。{0} 人のプレイヤーに通知しました。");
            // v1.6.2 — tunnel-friendly connections and direct asset downloads
            Add("启动联机服务", "Start multiplayer service", "対戦サービスを開始");
            Add("选择随游戏提供的 Solstice UNO 游戏 HTML（文件名可带版本号）；exe 校验后原样发给浏览器（本机、同一 Wi-Fi 或转发地址均可访问）。", "Choose the supplied Solstice UNO HTML (versioned filename allowed). After validation the host serves it unchanged to browsers on this PC, on the same Wi-Fi or through a forwarded address.", "ゲーム付属の Solstice UNO HTML を選択（バージョン付きファイル名も可）。検証後、この PC・同じ Wi-Fi・転送アドレスのブラウザーへそのまま配信します。");
            Add("端口默认 8765，HTTP + WebSocket 共用同一个 TCP 端口。可用穿透工具的 TCP 隧道指向本机端口；防火墙询问时请允许「专用网络」。", "Default port 8765; one TCP port carries both HTTP and WebSocket. A tunnelling tool's TCP tunnel can point to this local port. If Windows Firewall asks, allow Private networks.", "ポートは 8765。HTTP と WebSocket が同じ TCP ポートを使います。トンネルツールの TCP トンネルをこのローカルポートへ向けられます。ファイアウォールでは「プライベート ネットワーク」を許可してください。");
            Add("把网页地址和房间号发给朋友即可。通过内网穿透或反向代理访问时，这里会自动切换为对外的分享地址与 WS 地址。", "Share the page URL and room code with friends. When the room is reached through a tunnel or reverse proxy, the shared page and WS addresses switch to the external entry automatically.", "ページ URL とルーム番号を友達に共有するだけです。トンネルやリバースプロキシ経由でアクセスされた場合、共有ページと WS のアドレスは自動的に対外の入口へ切り替わります。");
            Add("发网页地址和房间号即可", "Share the page URL + room code", "ページ URL とルーム番号を共有");
            Add("已自动切换到新的分享地址", "Switched to the new share address automatically", "新しい共有アドレスに自動で切り替えました");
            Add("已识别转发地址: {0}", "Forwarded address detected: {0}", "転送アドレスを認識しました: {0}");
            Add("当前分享地址: {0}", "Current share address: {0}", "現在の共有アドレス: {0}");
            Add("HTTP + WebSocket · TCP · 本机 / 局域网 / 转发地址", "HTTP + WebSocket · TCP · local PC / LAN / forwarded address", "HTTP + WebSocket · TCP · この PC / LAN / 転送アドレス");
            Add("已导入：{0} · {1} KB · 将原样提供给浏览器（本机、局域网或转发地址）", "Imported: {0} · {1} KB · served unchanged to browsers on this PC, your LAN or a forwarded address", "読み込み済み：{0} · {1} KB · この PC・LAN・転送アドレスのブラウザーへそのまま配信");
            Add("发现新版本 Solstice LAN Host v{0}！\n\n是否立即打开下载链接？浏览器会直接下载对应版本的房主程序。", "New version available: Solstice LAN Host v{0}!\n\nOpen the download link now? Your browser will download the matching host executable directly.", "新しい版 Solstice LAN Host v{0} があります！\n\nダウンロードリンクをすぐに開きますか？対応するホスト実行ファイルをブラウザーが直接ダウンロードします。");
        }

        static void Add(string zh, string en, string ja) { En[zh] = en; Ja[zh] = ja; }

        static string LangFile()
        {
            string overridePath = Environment.GetEnvironmentVariable("SOLSTICE_UI_LANG_FILE");
            if (!string.IsNullOrEmpty(overridePath)) return overridePath;
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SolsticeLanHost", "ui-language.txt");
        }

        public static void Init()
        {
            string stored = "";
            try { if (File.Exists(LangFile())) stored = File.ReadAllText(LangFile(), Encoding.UTF8).Trim(); } catch { stored = ""; }
            if (stored == "zh" || stored == "en" || stored == "ja") { Current = stored; return; }
            string iso = "";
            try { iso = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant(); } catch { iso = ""; }
            Current = iso == "zh" ? "zh" : (iso == "ja" ? "ja" : "en");
        }

        public static void Set(string lang)
        {
            if (lang != "zh" && lang != "en" && lang != "ja") return;
            Current = lang;
            try
            {
                string file = LangFile();
                string dir = Path.GetDirectoryName(file);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(file, lang, new UTF8Encoding(false));
            }
            catch { }
        }

        public static string T(string zh)
        {
            if (string.IsNullOrEmpty(zh) || Current == "zh") return zh;
            string v;
            Dictionary<string, string> d = Current == "ja" ? Ja : En;
            return d.TryGetValue(zh, out v) ? v : zh;
        }

        public static string F(string zhTemplate, params object[] args)
        {
            string format = T(zhTemplate);
            try { return string.Format(CultureInfo.InvariantCulture, format, args); }
            catch { try { return string.Format(zhTemplate, args); } catch { return zhTemplate; } }
        }

        public static void Apply(Control root)
        {
            if (root == null || Current == "zh") return;
            if (!string.IsNullOrEmpty(root.Text))
            {
                string rootTr = T(root.Text);
                if (rootTr != root.Text) root.Text = rootTr;
            }
            foreach (Control c in root.Controls)
            {
                if (!string.IsNullOrEmpty(c.Text))
                {
                    string tr = T(c.Text);
                    if (!ReferenceEquals(tr, c.Text) && tr != c.Text) c.Text = tr;
                }
                Apply(c);
            }
        }
    }
}
