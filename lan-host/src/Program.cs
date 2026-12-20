using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Text.RegularExpressions;

[assembly: AssemblyTitle("Solstice LAN Host")]
[assembly: AssemblyDescription("Solstice UNO LAN host - imports Solstice UNO versioned HTML, serves it over HTTP and relays room messages over WebSocket (TCP).")]
[assembly: AssemblyCompany("回梦小依 (BackDream)")]
[assembly: AssemblyProduct("Solstice UNO · 至日优诺")]
[assembly: AssemblyCopyright("Copyright © 回梦小依 (BackDream)")]
[assembly: AssemblyTrademark("回梦小依 / BackDream")]
[assembly: AssemblyVersion("1.6.1.0")]
[assembly: AssemblyFileVersion("1.6.1.0")]
[assembly: AssemblyInformationalVersion("1.6.1 · 回梦小依 (BackDream)")]

namespace SolsticeLanHost
{
    static class Program
    {
        public const string GameHtmlLegacyFileName = "Solstice UNO.html";
        public const string GameHtmlExampleFileName = "Solstice UNO v1.10.1.html";
        // Accept the legacy unversioned name and any versioned name (v1.9.1, 1.9.1, v2.3.1-beta, ...).
        static readonly Regex GameHtmlNamePattern = new Regex(
            @"^Solstice UNO(?:[ _.-]*v?(?<version>\d+(?:\.\d+){1,3})(?:[-+][0-9A-Za-z.-]+)?)?\.html$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

        public static bool IsGameHtmlFileName(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) && GameHtmlNamePattern.IsMatch(fileName);
        }

        public static Version GetGameHtmlVersion(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return new Version(0, 0);
            Match m = GameHtmlNamePattern.Match(fileName);
            if (!m.Success || !m.Groups["version"].Success) return new Version(0, 0);
            Version v;
            return Version.TryParse(m.Groups["version"].Value, out v) ? v : new Version(0, 0);
        }

        // The remembered settings may point at an old unversioned name or an older version.
        // Look beside it and prefer the highest valid Solstice UNO version (tie: remembered file, then newest file).
        public static string FindPreferredGameHtml(string rememberedPath)
        {
            try
            {
                string dir = Path.GetDirectoryName(rememberedPath);
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return rememberedPath;
                string rememberedFull = null;
                try { rememberedFull = Path.GetFullPath(rememberedPath); } catch { }
                string best = null;
                Version bestVersion = null;
                bool bestIsRemembered = false;
                DateTime bestWrite = DateTime.MinValue;
                foreach (string file in Directory.GetFiles(dir, "*.html"))
                {
                    string name = Path.GetFileName(file);
                    if (!IsGameHtmlFileName(name)) continue;
                    Version version = GetGameHtmlVersion(name);
                    bool isRemembered = rememberedFull != null && string.Equals(Path.GetFullPath(file), rememberedFull, StringComparison.OrdinalIgnoreCase);
                    DateTime written = File.GetLastWriteTimeUtc(file);
                    bool take = false;
                    if (best == null) take = true;
                    else
                    {
                        int cmp = version.CompareTo(bestVersion);
                        if (cmp > 0) take = true;
                        else if (cmp == 0)
                        {
                            if (isRemembered && !bestIsRemembered) take = true;
                            else if (isRemembered == bestIsRemembered && written > bestWrite) take = true;
                        }
                    }
                    if (take) { best = file; bestVersion = version; bestIsRemembered = isRemembered; bestWrite = written; }
                }
                return best ?? rememberedPath;
            }
            catch { return rememberedPath; }
        }

        [STAThread]
        static int Main(string[] args)
        {
            string htmlPath = null;
            string logFile = null;
            string room = null;
            int port = 8765;
            bool portGiven = false;
            bool headless = false;
            bool autoStart = false;
            bool autoOpen = false;
            bool noOpen = false;
            HostLoc.Init();

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "--headless") headless = true;
                else if (a == "--start") autoStart = true;
                else if (a == "--open") autoOpen = true;
                else if (a == "--no-open") noOpen = true;
                else if (a == "--html" && i + 1 < args.Length) htmlPath = args[++i];
                else if (a == "--port" && i + 1 < args.Length)
                {
                    int p;
                    if (int.TryParse(args[++i], out p) && p >= 1024 && p <= 65535) { port = p; portGiven = true; }
                }
                else if (a == "--room" && i + 1 < args.Length) room = args[++i];
                else if (a == "--log" && i + 1 < args.Length) logFile = args[++i];
                else if (!a.StartsWith("--") && htmlPath == null && File.Exists(a) &&
                         (a.EndsWith(".html", StringComparison.OrdinalIgnoreCase) || a.EndsWith(".htm", StringComparison.OrdinalIgnoreCase)))
                {
                    htmlPath = a;
                }
            }

            if (headless)
            {
                try
                {
                    if (string.IsNullOrEmpty(htmlPath) || !File.Exists(htmlPath))
                    {
                        if (!string.IsNullOrEmpty(logFile)) File.AppendAllText(logFile, "ERROR: --html path is required in headless mode.\r\n");
                        return 2;
                    }
                    if (!IsGameHtmlFileName(Path.GetFileName(htmlPath)))
                    {
                        if (!string.IsNullOrEmpty(logFile)) File.AppendAllText(logFile, HostLoc.T("ERROR: 文件名必须是「Solstice UNO v<版本号>.html」或旧名「Solstice UNO.html」。") + "\r\n", new UTF8Encoding(false));
                        return 4;
                    }
                    byte[] bytes = File.ReadAllBytes(htmlPath);
                    LanServer server = new LanServer(bytes, Path.GetFileName(htmlPath), port, room);
                    server.LogFile = logFile;
                    server.Start();
                    Thread.Sleep(Timeout.Infinite);
                    return 0;
                }
                catch (Exception ex)
                {
                    if (!string.IsNullOrEmpty(logFile))
                    {
                        try { File.AppendAllText(logFile, "ERROR: " + ex.Message + "\r\n"); } catch { }
                    }
                    return 3;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate (object sender, ThreadExceptionEventArgs e)
            {
                try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "SolsticeLanHost-error.log"), DateTime.Now.ToString("s") + " " + e.Exception + Environment.NewLine); } catch { }
                MessageBox.Show(HostLoc.F("Solstice LAN Host 遇到错误：\r\n{0}", e.Exception.Message), "Solstice LAN Host", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            MainForm form = new MainForm(htmlPath, port, portGiven, room, autoStart, autoOpen, noOpen);
            Application.Run(form);
            return 0;
        }
    }

    static class DrawingUtil
    {
        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = radius * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0.1f) { p.AddRectangle(r); p.CloseFigure(); return p; }
            p.AddArc(r.X, r.Y, d, d, 180f, 90f);
            p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            p.CloseFigure();
            return p;
        }
    }

    sealed class RoundedPanel : Panel
    {
        public int Radius = 20;
        public Color FillColor = Color.White;
        public Color BorderColor = Color.FromArgb(214, 231, 247);
        public float BorderWidth = 1f;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.White;
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); UpdateRegion(); }
        protected override void OnResize(EventArgs eventargs) { base.OnResize(eventargs); UpdateRegion(); Invalidate(); }

        void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = DrawingUtil.RoundRect(new RectangleF(0, 0, Width, Height), Radius))
            {
                Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath path = DrawingUtil.RoundRect(r, Radius))
            {
                using (SolidBrush b = new SolidBrush(FillColor)) g.FillPath(b, path);
                if (BorderWidth > 0f)
                {
                    using (Pen pen = new Pen(BorderColor, BorderWidth)) g.DrawPath(pen, path);
                }
            }
        }
    }

    sealed class PillButton : Button
    {
        public bool Primary;
        bool _hover;
        bool _press;

        public PillButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width > 0 && Height > 0)
            {
                using (GraphicsPath path = DrawingUtil.RoundRect(new RectangleF(0, 0, Width, Height), Height / 2f))
                {
                    Region = new Region(path);
                }
            }
            Invalidate();
        }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _press = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { _press = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _press = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            Color fore;
            using (GraphicsPath path = DrawingUtil.RoundRect(r, Height / 2f))
            {
                if (!Enabled)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(233, 241, 249))) g.FillPath(b, path);
                    using (Pen pen = new Pen(Color.FromArgb(219, 232, 244), 1f)) g.DrawPath(pen, path);
                    fore = Color.FromArgb(154, 179, 201);
                }
                else if (Primary)
                {
                    Color a = Color.FromArgb(124, 198, 255);
                    Color b = Color.FromArgb(69, 146, 225);
                    if (_hover) { a = Color.FromArgb(144, 211, 255); b = Color.FromArgb(82, 161, 238); }
                    if (_press) { a = Color.FromArgb(103, 182, 246); b = Color.FromArgb(57, 131, 209); }
                    using (LinearGradientBrush br = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), a, b, 20f)) g.FillPath(br, path);
                    using (Pen pen = new Pen(Color.FromArgb(85, 255, 255, 255), 1.2f)) g.DrawPath(pen, path);
                    fore = Color.White;
                }
                else
                {
                    Color fill = _press ? Color.FromArgb(219, 238, 254) : (_hover ? Color.FromArgb(235, 247, 255) : Color.FromArgb(247, 251, 255));
                    Color border = _hover ? Color.FromArgb(151, 201, 240) : Color.FromArgb(210, 228, 244);
                    using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, path);
                    using (Pen pen = new Pen(border, 1.1f)) g.DrawPath(pen, path);
                    fore = Color.FromArgb(43, 112, 173);
                }
                if (Focused && ShowFocusCues)
                {
                    using (GraphicsPath inner = DrawingUtil.RoundRect(new RectangleF(4, 4, Width - 9f, Height - 9f), Height / 2f - 3f))
                    using (Pen fp = new Pen(Primary ? Color.FromArgb(190, 255, 255, 255) : Color.FromArgb(78, 150, 214), 1.2f))
                    {
                        fp.DashStyle = DashStyle.Dot;
                        g.DrawPath(fp, inner);
                    }
                }
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }

    sealed class Chip : Control
    {
        public int PadX = 11;
        public Color FillColor = Color.FromArgb(233, 245, 255);
        public Color BorderColor = Color.FromArgb(204, 227, 247);
        public bool AutoWidthChip = true;

        public Chip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(47, 117, 181);
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Height = 26;
            TabStop = false;
        }

        public void SetLook(Color fill, Color fore, Color border)
        {
            FillColor = fill; ForeColor = fore; BorderColor = border; Invalidate();
        }

        void RefreshWidth()
        {
            if (!AutoWidthChip) return;
            int w = TextRenderer.MeasureText(Text ?? "", Font).Width + PadX * 2;
            if (w < 24) w = 24;
            Width = w;
        }
        void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = DrawingUtil.RoundRect(new RectangleF(0, 0, Width, Height), Height / 2f))
            {
                Region = new Region(path);
            }
        }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); RefreshWidth(); UpdateRegion(); Invalidate(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); RefreshWidth(); UpdateRegion(); Invalidate(); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); UpdateRegion(); Invalidate(); }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); UpdateRegion(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (GraphicsPath path = DrawingUtil.RoundRect(r, Height / 2f))
            {
                using (SolidBrush b = new SolidBrush(FillColor)) g.FillPath(b, path);
                using (Pen pen = new Pen(BorderColor, 1f)) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text ?? "", Font, new Rectangle(0, 0, Width, Height), ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }
    }

    sealed class MainForm : Form
    {
        TextBox _txtHtml, _txtUrls, _txtShareUrl, _txtLog;
        Label _lblHtmlInfo, _lblRoom, _lblCopied;
        NumericUpDown _numPort;
        PillButton _btnBrowse, _btnStart, _btnStop, _btnOpen, _btnCopy, _btnCopyWs;
        Chip _chipProtocol, _chipState, _chipRoom;
        LanServer _server;
        byte[] _htmlBytes;
        string _htmlPath = "";
        string _htmlName = "";
        string _roomSeed;
        readonly string _argHtml;
        readonly int _argPort;
        readonly bool _argPortGiven;
        readonly bool _autoStart, _autoOpen, _noOpen;
        readonly string _settingsFile;

        static readonly Color Ink = Color.FromArgb(27, 52, 77);
        static readonly Color Muted = Color.FromArgb(99, 127, 153);
        static readonly Color AccentDark = Color.FromArgb(38, 105, 172);
        static readonly Color Paper = Color.FromArgb(249, 252, 255);
        static readonly Color Line = Color.FromArgb(213, 230, 246);

        public MainForm(string htmlArg, int port, bool portGiven, string room, bool autoStart, bool autoOpen, bool noOpen)
        {
            _argHtml = htmlArg;
            _argPort = port;
            _argPortGiven = portGiven;
            _roomSeed = room;
            _autoStart = autoStart;
            _autoOpen = autoOpen;
            _noOpen = noOpen;
            _settingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SolsticeLanHost", "settings.txt");
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Icon = LoadAppIcon();
            AllowDrop = true;
            DragEnter += OnHtmlDragEnter;
            DragDrop += OnHtmlDragDrop;
            BuildUi();
            LoadSettingsAndHtml();
            Shown += delegate
            {
                if (_autoStart && _htmlBytes != null)
                {
                    try { BeginInvoke(new Action(StartService)); } catch { }
                }
            };
            FormClosing += delegate
            {
                SaveSettings();
                if (_server != null) { try { _server.Stop(); } catch { } }
            };
        }

        static Icon LoadAppIcon()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream("SolsticeLanHost.solstice.ico"))
                {
                    if (s != null)
                    {
                        using (Icon tmp = new Icon(s, 64, 64)) return (Icon)tmp.Clone();
                    }
                }
            }
            catch { }
            try { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            return SystemIcons.Application;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) return;
            using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(0, 0, Width + 1, Height + 1),
                Color.FromArgb(248, 252, 255), Color.FromArgb(232, 244, 254), 135f))
            {
                g.FillRectangle(bg, r);
            }
            using (SolidBrush b1 = new SolidBrush(Color.FromArgb(70, 211, 235, 255))) g.FillEllipse(b1, Width - 360, -220, 620, 480);
            using (SolidBrush b2 = new SolidBrush(Color.FromArgb(58, 215, 235, 255))) g.FillEllipse(b2, -220, Height - 300, 520, 460);
            using (SolidBrush b3 = new SolidBrush(Color.FromArgb(36, 255, 255, 255))) g.FillEllipse(b3, Width / 2 - 210, -130, 420, 270);
            using (Pen p = new Pen(Color.FromArgb(24, 111, 166, 219), 1f))
            {
                g.DrawEllipse(p, Width - 250, 32, 330, 330);
                g.DrawEllipse(p, Width - 305, -22, 440, 440);
            }
        }

        Label MakeLabel(string text, float size, FontStyle style, Color color, int x, int y, int w, int h, ContentAlignment align)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI", size, style);
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.AutoSize = false;
            l.Location = new Point(x, y);
            l.Size = new Size(w, h);
            l.TextAlign = align;
            l.UseMnemonic = false;
            return l;
        }

        RoundedPanel MakeCard(int x, int y, int w, int h, AnchorStyles anchor)
        {
            RoundedPanel card = new RoundedPanel();
            card.Location = new Point(x, y);
            card.Size = new Size(w, h);
            card.Radius = 22;
            card.FillColor = Color.FromArgb(253, 254, 255);
            card.BorderColor = Line;
            card.BackColor = Color.FromArgb(253, 254, 255);
            card.Anchor = anchor;
            Controls.Add(card);
            return card;
        }

        RoundedPanel WrapBox(Control inner, int x, int y, int w, int h, Padding pad, Color fill, Color border, AnchorStyles anchor)
        {
            RoundedPanel box = new RoundedPanel();
            box.Location = new Point(x, y);
            box.Size = new Size(w, h);
            box.Radius = 10;
            box.FillColor = fill;
            box.BorderColor = border;
            box.BackColor = fill;
            box.Padding = pad;
            box.Anchor = anchor;
            inner.Dock = DockStyle.Fill;
            inner.BackColor = fill;
            if (inner is TextBoxBase) ((TextBoxBase)inner).BorderStyle = BorderStyle.None;
            else if (inner is UpDownBase) ((UpDownBase)inner).BorderStyle = BorderStyle.None;
            box.Controls.Add(inner);
            return box;
        }

        void AddStep(RoundedPanel card, string number, string title, string subtitle)
        {
            Chip step = new Chip();
            step.AutoWidthChip = false;
            step.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            step.Size = new Size(38, 24);
            step.Location = new Point(20, 16);
            step.Text = number;
            step.SetLook(Color.FromArgb(227, 243, 255), Color.FromArgb(53, 128, 198), Color.FromArgb(199, 226, 248));
            card.Controls.Add(step);
            Label t = MakeLabel(title, 12F, FontStyle.Bold, Color.FromArgb(24, 65, 102), 68, 10, 560, 26, ContentAlignment.MiddleLeft);
            t.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            card.Controls.Add(t);
            Label s = MakeLabel(subtitle, 9F, FontStyle.Regular, Muted, 68, 35, 748, 22, ContentAlignment.MiddleLeft);
            s.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.Add(s);
        }

        void BuildUi()
        {
            Text = "Solstice LAN Host · 局域网房主";
            ClientSize = new Size(900, 796);
            MinimumSize = new Size(872, 820);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 248, 254);
            ForeColor = Ink;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AllowDrop = true;

            // header
            PictureBox logo = new PictureBox();
            logo.Location = new Point(24, 16);
            logo.Size = new Size(66, 66);
            logo.BackColor = Color.Transparent;
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            try { using (Icon big = new Icon(Icon, new Size(128, 128))) logo.Image = big.ToBitmap(); } catch { }
            Controls.Add(logo);
            Label title = MakeLabel("Solstice LAN Host", 22F, FontStyle.Bold, Color.FromArgb(23, 61, 97), 102, 12, 540, 40, ContentAlignment.MiddleLeft);
            Controls.Add(title);
            Label sub = MakeLabel("局域网房主 · 导入 Solstice UNO 游戏 HTML、启动联机并分享地址", 9.5F, FontStyle.Regular, Color.FromArgb(91, 126, 155), 104, 52, 520, 24, ContentAlignment.MiddleLeft);
            Controls.Add(sub);
            AddLanguageLinks();
            _chipProtocol = new Chip();
            _chipProtocol.AutoWidthChip = false;
            _chipProtocol.Location = new Point(652, 22);
            _chipProtocol.Size = new Size(222, 30);
            _chipProtocol.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            _chipProtocol.Text = "HTTP + WebSocket · TCP";
            _chipProtocol.SetLook(Color.FromArgb(232, 245, 255), Color.FromArgb(41, 111, 178), Color.FromArgb(192, 222, 247));
            _chipProtocol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(_chipProtocol);
            Label byline = MakeLabel("v1.6.1 · 回梦小依 (BackDream)", 8.5F, FontStyle.Regular, Color.FromArgb(111, 143, 170), 652, 55, 222, 20, ContentAlignment.MiddleRight);
            byline.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(byline);

            // 01 import HTML
            RoundedPanel card1 = MakeCard(26, 96, 848, 132, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AddStep(card1, "01", "导入游戏文件", "选择随游戏提供的 Solstice UNO 游戏 HTML（文件名可带版本号）；exe 校验后原样发给同一局域网的浏览器。");
            _txtHtml = new TextBox();
            _txtHtml.ReadOnly = true;
            _txtHtml.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            _txtHtml.ForeColor = Muted;
            _txtHtml.Text = "尚未导入 · 也可将 Solstice UNO 游戏 HTML（文件名可带版本号）拖进窗口";
            RoundedPanel htmlBox = WrapBox(_txtHtml, 20, 66, 650, 34, new Padding(13, 6, 12, 4), Color.FromArgb(246, 251, 255), Color.FromArgb(223, 237, 249), AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            card1.Controls.Add(htmlBox);
            _btnBrowse = new PillButton();
            _btnBrowse.Text = "导入游戏文件…";
            _btnBrowse.Location = new Point(686, 65);
            _btnBrowse.Size = new Size(142, 36);
            _btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnBrowse.Click += delegate { using (OpenFileDialog dlg = new OpenFileDialog()) { dlg.Filter = HostLoc.T("Solstice UNO 游戏文件 (Solstice UNO*.html)|Solstice UNO*.html|所有文件 (*.*)|*.*"); dlg.Title = HostLoc.T("导入 Solstice UNO 游戏文件"); if (dlg.ShowDialog(this) == DialogResult.OK) LoadHtml(dlg.FileName, true); } };
            card1.Controls.Add(_btnBrowse);
            _lblHtmlInfo = MakeLabel("尚未导入 · 文件名须为 Solstice UNO*.html（可带版本号；旧名 Solstice UNO.html 仍兼容）", 8.25F, FontStyle.Regular, Muted, 21, 106, 650, 18, ContentAlignment.MiddleLeft);
            _lblHtmlInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card1.Controls.Add(_lblHtmlInfo);

            // 02 server
            RoundedPanel card2 = MakeCard(26, 240, 848, 118, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AddStep(card2, "02", "启动局域网服务", "端口默认 8765；传输协议为 HTTP + WebSocket（TCP）。防火墙询问时请允许「专用网络」。");
            _numPort = new NumericUpDown();
            _numPort.Minimum = 1024;
            _numPort.Maximum = 65535;
            _numPort.Value = 8765;
            _numPort.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _numPort.ForeColor = Ink;
            _numPort.TextAlign = HorizontalAlignment.Center;
            RoundedPanel portBox = WrapBox(_numPort, 20, 70, 112, 35, new Padding(8, 6, 8, 4), Color.FromArgb(246, 251, 255), Color.FromArgb(223, 237, 249), AnchorStyles.Top | AnchorStyles.Left);
            card2.Controls.Add(portBox);
            _btnStart = new PillButton();
            _btnStart.Primary = true;
            _btnStart.Text = "启动局域网服务";
            _btnStart.Location = new Point(146, 69);
            _btnStart.Size = new Size(154, 37);
            _btnStart.Click += delegate { StartService(); };
            card2.Controls.Add(_btnStart);
            _btnStop = new PillButton();
            _btnStop.Text = "停止";
            _btnStop.Location = new Point(310, 69);
            _btnStop.Size = new Size(86, 37);
            _btnStop.Enabled = false;
            _btnStop.Click += delegate { StopService(); };
            card2.Controls.Add(_btnStop);
            _btnOpen = new PillButton();
            _btnOpen.Text = "打开房主页面";
            _btnOpen.Location = new Point(406, 69);
            _btnOpen.Size = new Size(154, 37);
            _btnOpen.Enabled = false;
            _btnOpen.Click += delegate { OpenHostPage(); };
            card2.Controls.Add(_btnOpen);
            _chipState = new Chip();
            _chipState.AutoWidthChip = false;
            _chipState.Location = new Point(724, 72);
            _chipState.Size = new Size(104, 30);
            _chipState.Text = "● 未启动";
            _chipState.SetLook(Color.FromArgb(240, 246, 252), Color.FromArgb(117, 142, 166), Color.FromArgb(222, 234, 245));
            _chipState.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card2.Controls.Add(_chipState);

            // 03 share
            RoundedPanel card3 = MakeCard(26, 370, 848, 156, AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            AddStep(card3, "03", "分享给朋友", "朋友用同一 Wi-Fi 打开网页地址即可加入；若在大厅手动填写连接地址，请复制 WS 地址（ws://…/ws）。");
            _lblCopied = MakeLabel("网页地址和 WS 地址都要告诉朋友", 8.5F, FontStyle.Regular, Muted, 470, 16, 358, 22, ContentAlignment.MiddleRight);
            _lblCopied.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card3.Controls.Add(_lblCopied);
            _chipRoom = new Chip();
            _chipRoom.AutoWidthChip = false;
            _chipRoom.Location = new Point(20, 65);
            _chipRoom.Size = new Size(54, 24);
            _chipRoom.Text = "房间号";
            _chipRoom.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            _chipRoom.SetLook(Color.FromArgb(235, 246, 255), Color.FromArgb(81, 127, 166), Color.FromArgb(211, 231, 248));
            card3.Controls.Add(_chipRoom);
            _lblRoom = MakeLabel("----", 27F, FontStyle.Bold, Color.FromArgb(161, 185, 205), 82, 55, 188, 48, ContentAlignment.MiddleLeft);
            card3.Controls.Add(_lblRoom);
            _txtShareUrl = new TextBox();
            _txtShareUrl.ReadOnly = true;
            _txtShareUrl.Font = new Font("Consolas", 10.5F, FontStyle.Regular);
            _txtShareUrl.ForeColor = Color.FromArgb(38, 94, 140);
            _txtShareUrl.Text = "";
            RoundedPanel shareBox = WrapBox(_txtShareUrl, 274, 69, 304, 34, new Padding(11, 6, 9, 4), Color.FromArgb(246, 251, 255), Color.FromArgb(223, 237, 249), AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            card3.Controls.Add(shareBox);
            _btnCopy = new PillButton();
            _btnCopy.Text = "复制网页地址";
            _btnCopy.Location = new Point(588, 68);
            _btnCopy.Size = new Size(108, 36);
            _btnCopy.Enabled = false;
            _btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnCopy.Click += delegate
            {
                if (_server == null) return;
                CopyShareText(_server.PrimaryLanUrl, false);
            };
            card3.Controls.Add(_btnCopy);
            _btnCopyWs = new PillButton();
            _btnCopyWs.Text = "复制 WS 地址";
            _btnCopyWs.Location = new Point(704, 68);
            _btnCopyWs.Size = new Size(124, 36);
            _btnCopyWs.Enabled = false;
            _btnCopyWs.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnCopyWs.Click += delegate
            {
                if (_server == null) return;
                CopyShareText(_server.PrimaryWsUrl, true);
            };
            card3.Controls.Add(_btnCopyWs);
            _txtUrls = new TextBox();
            _txtUrls.Multiline = true;
            _txtUrls.ReadOnly = true;
            _txtUrls.ScrollBars = ScrollBars.Vertical;
            _txtUrls.Font = new Font("Consolas", 9F, FontStyle.Regular);
            _txtUrls.ForeColor = Color.FromArgb(64, 96, 123);
            RoundedPanel urlsBox = WrapBox(_txtUrls, 20, 108, 808, 38, new Padding(11, 5, 10, 4), Color.FromArgb(248, 252, 255), Color.FromArgb(225, 238, 249), AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
            urlsBox.Radius = 9;
            card3.Controls.Add(urlsBox);
            _txtUrls.MouseDoubleClick += delegate { CopyListedUrl(); };

            // 04 log
            RoundedPanel card4 = MakeCard(26, 538, 848, 216, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
            Chip logChip = new Chip();
            logChip.AutoWidthChip = false;
            logChip.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            logChip.Location = new Point(20, 14);
            logChip.Size = new Size(44, 24);
            logChip.Text = "LOG";
            logChip.SetLook(Color.FromArgb(235, 242, 250), Color.FromArgb(93, 128, 161), Color.FromArgb(216, 230, 243));
            card4.Controls.Add(logChip);
            Label logTitle = MakeLabel("运行日志", 12F, FontStyle.Bold, Color.FromArgb(24, 65, 102), 76, 9, 500, 26, ContentAlignment.MiddleLeft);
            card4.Controls.Add(logTitle);
            Label logHint = MakeLabel("可复制日志 · 关闭窗口即停止服务", 8.5F, FontStyle.Regular, Color.FromArgb(122, 148, 171), 470, 12, 358, 20, ContentAlignment.MiddleRight);
            logHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card4.Controls.Add(logHint);
            _txtLog = new TextBox();
            _txtLog.Multiline = true;
            _txtLog.ReadOnly = true;
            _txtLog.ScrollBars = ScrollBars.Vertical;
            _txtLog.Font = new Font("Consolas", 9F, FontStyle.Regular);
            _txtLog.ForeColor = Color.FromArgb(48, 77, 103);
            RoundedPanel logBox = WrapBox(_txtLog, 20, 48, 808, 152, new Padding(12, 8, 10, 7), Color.FromArgb(247, 251, 255), Color.FromArgb(224, 237, 249), AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
            logBox.Radius = 12;
            card4.Controls.Add(logBox);

            // footer
            Label footL = MakeLabel("© 2026 回梦小依 (BackDream) · Solstice LAN Host 1.6.1", 8.5F, FontStyle.Regular, Color.FromArgb(117, 144, 168), 27, 764, 360, 22, ContentAlignment.MiddleLeft);
            footL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(footL);
            LinkLabel newsLink = new LinkLabel();
            newsLink.Text = "更新公告";
            newsLink.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            newsLink.AutoSize = true;
            newsLink.Location = new Point(378, 764);
            newsLink.BackColor = Color.Transparent;
            newsLink.LinkColor = Color.FromArgb(48, 120, 188);
            newsLink.ActiveLinkColor = Color.FromArgb(34, 94, 155);
            newsLink.VisitedLinkColor = Color.FromArgb(48, 120, 188);
            newsLink.LinkBehavior = LinkBehavior.HoverUnderline;
            newsLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            newsLink.TabStop = true;
            newsLink.Click += delegate { using (NewsForm dlg = new NewsForm(Icon)) dlg.ShowDialog(this); };
            Controls.Add(newsLink);
            Label footR = MakeLabel("HTTP + WebSocket · TCP · 仅局域网通信", 8.5F, FontStyle.Regular, Color.FromArgb(117, 144, 168), 540, 764, 334, 22, ContentAlignment.MiddleRight);
            footR.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(footR);

            // drag & drop HTML onto the cards
            RoundedPanel[] dropCards = new RoundedPanel[] { card1, card2, card3, card4 };
            for (int i = 0; i < dropCards.Length; i++)
            {
                dropCards[i].AllowDrop = true;
                dropCards[i].DragEnter += OnHtmlDragEnter;
                dropCards[i].DragDrop += OnHtmlDragDrop;
            }
            HostLoc.Apply(this);
        }

        void AddLanguageLinks()
        {
            string[] codes = new string[] { "zh", "en", "ja" };
            string[] labels = new string[] { "中文", "EN", "日本語" };
            int x = 446;
            for (int i = 0; i < codes.Length; i++)
            {
                string code = codes[i];
                LinkLabel link = new LinkLabel();
                link.Text = labels[i];
                link.AutoSize = true;
                link.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                link.Location = new Point(x, 25);
                link.BackColor = Color.Transparent;
                link.LinkColor = code == HostLoc.Current ? Color.FromArgb(27, 91, 154) : Color.FromArgb(108, 141, 171);
                link.ActiveLinkColor = Color.FromArgb(23, 76, 130);
                link.VisitedLinkColor = link.LinkColor;
                link.LinkBehavior = LinkBehavior.HoverUnderline;
                link.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                link.TabStop = true;
                link.Click += delegate { SwitchLanguage(code); };
                Controls.Add(link);
                link.BringToFront();
                x += i == 1 ? 38 : 46;
            }
        }

        void SwitchLanguage(string lang)
        {
            if (lang == HostLoc.Current) return;
            string oldLog = _txtLog != null ? _txtLog.Text : "";
            if (_server != null) _server.OnLog = null;
            HostLoc.Set(lang);
            SuspendLayout();
            Controls.Clear();
            BuildUi();
            ResumeLayout(true);
            if (_htmlBytes != null)
            {
                _txtHtml.Text = _htmlPath;
                _txtHtml.ForeColor = Ink;
                _lblHtmlInfo.Text = HostLoc.F("已导入：{0} · {1} KB · 将原样提供给同一局域网内的浏览器", _htmlName, _htmlBytes.Length / 1024);
                _lblHtmlInfo.ForeColor = AccentDark;
            }
            if (_server != null)
            {
                _server.OnLog = AppendLog;
                _lblRoom.Text = _server.RoomCode;
                _lblRoom.ForeColor = Color.FromArgb(30, 93, 147);
                _txtShareUrl.Text = _server.PrimaryLanUrl;
                _txtUrls.Text = string.Join("\r\n", _server.CopyableUrls);
                _chipState.Text = HostLoc.T("● 运行中");
                _chipState.SetLook(Color.FromArgb(230, 248, 242), Color.FromArgb(40, 140, 117), Color.FromArgb(190, 229, 219));
            }
            if (!string.IsNullOrEmpty(oldLog)) _txtLog.Text = oldLog;
            UpdateButtons();
            AppendLog(HostLoc.T("界面语言已切换。"));
        }

        void OnHtmlDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        void OnHtmlDragDrop(object sender, DragEventArgs e)
        {
            if (_server != null)
            {
                MessageBox.Show(this, HostLoc.T("请先停止局域网服务，再导入另一个 Solstice UNO 游戏 HTML。"), HostLoc.T("服务运行中"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string[] files = e.Data != null ? e.Data.GetData(DataFormats.FileDrop) as string[] : null;
            if (files == null) return;
            for (int i = 0; i < files.Length; i++)
            {
                if (files[i].EndsWith(".html", StringComparison.OrdinalIgnoreCase) || files[i].EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                {
                    LoadHtml(files[i], true);
                    break;
                }
            }
        }

        void LoadSettingsAndHtml()
        {
            string stored = "";
            try { if (File.Exists(_settingsFile)) stored = File.ReadAllText(_settingsFile).Trim(); }
            catch { stored = ""; }
            _numPort.Value = _argPortGiven ? _argPort : 8765;
            string use = !string.IsNullOrEmpty(_argHtml) ? _argHtml : stored;
            if (string.IsNullOrEmpty(_argHtml) && !string.IsNullOrEmpty(use))
                use = FindPreferredGameHtml(use);
            if (!string.IsNullOrEmpty(use) && File.Exists(use))
            {
                LoadHtml(use, false);
            }
            else
            {
                AppendLog(HostLoc.F("欢迎使用 Solstice LAN Host。先导入随游戏提供的 Solstice UNO 游戏 HTML（文件名可带版本号，如 {0}），再启动局域网服务。", Program.GameHtmlExampleFileName));
            }
        }

        // The remembered settings may point at an old unversioned name or an older version.
        // Look beside it and prefer the highest valid Solstice UNO version (tie: remembered file, then newest file).
        string FindPreferredGameHtml(string rememberedPath)
        {
            return Program.FindPreferredGameHtml(rememberedPath);
        }

        void SaveSettings()
        {
            try
            {
                if (string.IsNullOrEmpty(_htmlPath)) return;
                string dir = Path.GetDirectoryName(_settingsFile);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(_settingsFile, _htmlPath, new UTF8Encoding(false));
            }
            catch { }
        }

        void LoadHtml(string path, bool announce)
        {
            try
            {
                if (_server != null) throw new InvalidOperationException(HostLoc.T("请先停止局域网服务，再更换导入的游戏文件。"));
                string full = Path.GetFullPath(path);
                if (!File.Exists(full)) throw new FileNotFoundException(HostLoc.T("找不到 Solstice UNO 游戏 HTML 文件。"), full);
                FileInfo fi = new FileInfo(full);
                if (!Program.IsGameHtmlFileName(fi.Name))
                    throw new InvalidOperationException(HostLoc.T("文件名必须为「Solstice UNO v<版本号>.html」或旧名「Solstice UNO.html」（版本号可不同）。请选择随游戏提供的 Solstice UNO 游戏 HTML。"));
                if (fi.Length > 12 * 1024 * 1024) throw new InvalidOperationException(HostLoc.T("Solstice UNO 游戏 HTML 超过 12 MB，无法导入。"));
                byte[] bytes = File.ReadAllBytes(full);
                string peek = Encoding.UTF8.GetString(bytes, 0, Math.Min(bytes.Length, 2048)).ToLowerInvariant();
                if (peek.IndexOf("<html") < 0 && peek.IndexOf("<!doctype html") < 0)
                    throw new InvalidOperationException(HostLoc.T("这不是可用的 Solstice UNO 游戏文件（找不到 HTML 文档标记）。"));
                _htmlBytes = bytes;
                _htmlPath = full;
                _htmlName = fi.Name;
                _txtHtml.Text = full;
                _txtHtml.ForeColor = Ink;
                _lblHtmlInfo.Text = HostLoc.F("已导入：{0} · {1} KB · 将原样提供给同一局域网内的浏览器", fi.Name, bytes.Length / 1024);
                _lblHtmlInfo.ForeColor = AccentDark;
                UpdateButtons();
                AppendLog(HostLoc.F("已导入游戏文件：{0}（{1} 字节）", full, bytes.Length));
            }
            catch (Exception ex)
            {
                AppendLog(HostLoc.F("导入失败：{0}", ex.Message));
                if (announce) MessageBox.Show(this, ex.Message, HostLoc.T("无法导入游戏文件"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void UpdateButtons()
        {
            bool running = _server != null;
            _btnStart.Enabled = !running && _htmlBytes != null;
            _btnStop.Enabled = running;
            _btnOpen.Enabled = running;
            _btnCopy.Enabled = running;
            _btnCopyWs.Enabled = running;
            _btnBrowse.Enabled = !running;
            _numPort.Enabled = !running;
        }

        void StartService()
        {
            if (_server != null) return;
            if (_htmlBytes == null)
            {
                MessageBox.Show(this, HostLoc.F("请先导入游戏入口 Solstice UNO 游戏 HTML（如 {0}，旧名 Solstice UNO.html 也可）。", Program.GameHtmlExampleFileName), HostLoc.T("还需要导入游戏文件"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int port = (int)_numPort.Value;
            try
            {
                try { string dir = Path.GetDirectoryName(_settingsFile); if (!Directory.Exists(dir)) Directory.CreateDirectory(dir); } catch { }
                if (string.IsNullOrEmpty(_roomSeed)) _roomSeed = LanServer.GenerateRoomCode();
                LanServer server = new LanServer(_htmlBytes, _htmlName, port, _roomSeed);
                _roomSeed = server.RoomCode;
                server.OnLog = AppendLog;
                server.LogFile = Path.Combine(Path.GetDirectoryName(_settingsFile), "last-run.log");
                server.Start();
                _server = server;
                _lblRoom.Text = server.RoomCode;
                _lblRoom.ForeColor = Color.FromArgb(30, 93, 147);
                _txtShareUrl.Text = server.PrimaryLanUrl;
                _txtUrls.Text = string.Join("\r\n", server.CopyableUrls);
                _chipState.Text = HostLoc.T("● 运行中");
                _chipState.SetLook(Color.FromArgb(230, 248, 242), Color.FromArgb(40, 140, 117), Color.FromArgb(190, 229, 219));
                _lblCopied.Text = HostLoc.T("网页地址和 WS 地址都要告诉朋友");
                _lblCopied.ForeColor = Muted;
                UpdateButtons();
                if (_autoOpen && !_noOpen) OpenHostPage();
            }
            catch (Exception ex)
            {
                _server = null;
                string msg = HostLoc.F("端口 {0} 启动失败。请换一个 1024–65535 的端口，或检查是否有其他程序占用。\r\n{1}", port, ex.Message);
                AppendLog(HostLoc.F("启动失败：{0}", ex.Message));
                MessageBox.Show(this, msg, HostLoc.T("无法启动局域网服务"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateButtons();
            }
        }

        void StopService()
        {
            if (_server == null) return;
            _server.Stop();
            _server = null;
            _lblRoom.Text = "----";
            _lblRoom.ForeColor = Color.FromArgb(161, 185, 205);
            _txtShareUrl.Text = "";
            _txtUrls.Text = "";
            _chipState.Text = HostLoc.T("● 已停止");
            _chipState.SetLook(Color.FromArgb(240, 246, 252), Color.FromArgb(117, 142, 166), Color.FromArgb(222, 234, 245));
            _lblCopied.Text = HostLoc.T("网页地址和 WS 地址都要告诉朋友");
            _lblCopied.ForeColor = Muted;
            UpdateButtons();
        }

        void CopyShareText(string url, bool websocket)
        {
            if (_server == null || string.IsNullOrEmpty(url)) return;
            try
            {
                Clipboard.SetText(url);
                _lblCopied.Text = HostLoc.T(websocket ? "已复制 WS 地址 ✓" : "已复制网页地址 ✓");
                _lblCopied.ForeColor = AccentDark;
                AppendLog(HostLoc.F(websocket ? "已复制 WebSocket 加入地址：{0}" : "已复制网页地址：{0}", url));
            }
            catch (Exception ex)
            {
                _lblCopied.Text = HostLoc.T("复制失败，请从下方清单手动复制");
                _lblCopied.ForeColor = Color.FromArgb(190, 85, 91);
                AppendLog(HostLoc.F("复制失败: {0}", ex.Message));
            }
        }

        void CopyListedUrl()
        {
            if (_server == null || _txtUrls == null) return;
            int index = _txtUrls.GetLineFromCharIndex(_txtUrls.SelectionStart);
            string[] lines = _txtUrls.Lines;
            if (index < 0 || index >= lines.Length) return;
            string value = lines[index].Trim();
            if (value.Length == 0) return;
            bool websocket = value.StartsWith("ws://", StringComparison.OrdinalIgnoreCase) || value.StartsWith("wss://", StringComparison.OrdinalIgnoreCase);
            CopyShareText(value, websocket);
        }

        void OpenHostPage()
        {
            if (_server == null) return;
            string url = "http://127.0.0.1:" + _server.Port + "/";
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                AppendLog(HostLoc.F("已请求浏览器打开房主页面：{0}", url));
            }
            catch (Exception ex)
            {
                AppendLog(HostLoc.F("无法自动打开浏览器，请手动访问 {0}：{1}", url, ex.Message));
                MessageBox.Show(this, HostLoc.F("请手动在浏览器打开：\r\n{0}", url), HostLoc.T("打开房主页面"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void AppendLog(string line)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(AppendLog), line); } catch { }
                return;
            }
            if (_txtLog == null) return;
            if (_txtLog.TextLength > 60000) _txtLog.Text = _txtLog.Text.Substring(_txtLog.TextLength - 40000);
            _txtLog.AppendText(line + Environment.NewLine);
        }
    }

    sealed class NewsForm : Form
    {
        public NewsForm(Icon appIcon)
        {
            Text = HostLoc.T("更新公告 · Solstice LAN Host");
            ClientSize = new Size(620, 590);
            MinimumSize = new Size(560, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            KeyPreview = true;
            BackColor = Color.FromArgb(241, 248, 254);
            ForeColor = Color.FromArgb(27, 52, 77);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            if (appIcon != null) Icon = appIcon;

            Label title = new Label();
            title.Text = HostLoc.T("更新公告");
            title.Font = new Font(HostLoc.Current == "zh" ? "Microsoft YaHei UI" : "Segoe UI", 21F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(23, 61, 97);
            title.AutoSize = false;
            title.Location = new Point(24, 18);
            title.Size = new Size(450, 44);
            title.BackColor = Color.Transparent;
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "Solstice LAN Host v1.6.1 · 2026-12-20";
            sub.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            sub.ForeColor = Color.FromArgb(91, 126, 155);
            sub.AutoSize = false;
            sub.Location = new Point(26, 62);
            sub.Size = new Size(560, 24);
            sub.BackColor = Color.Transparent;
            Controls.Add(sub);

            LinkLabel check = new LinkLabel();
            check.Text = HostLoc.T("检查更新");
            check.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            check.AutoSize = true;
            check.Location = new Point(596 - check.PreferredWidth, 21);
            check.BackColor = Color.Transparent;
            check.LinkColor = Color.FromArgb(40, 111, 177);
            check.ActiveLinkColor = Color.FromArgb(27, 85, 143);
            check.VisitedLinkColor = Color.FromArgb(40, 111, 177);
            check.LinkBehavior = LinkBehavior.HoverUnderline;
            check.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            check.Click += async (sender, e) => { await CheckForUpdatesAsync(check); };
            Controls.Add(check);
            check.BringToFront();

            RichTextBox box = new RichTextBox();
            box.ReadOnly = true;
            box.DetectUrls = false;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.BackColor = Color.FromArgb(249, 252, 255);
            box.ForeColor = Color.FromArgb(45, 73, 98);
            box.Font = new Font(HostLoc.Current == "zh" ? "Microsoft YaHei UI" : "Segoe UI", 10F, FontStyle.Regular);
            box.ScrollBars = RichTextBoxScrollBars.Vertical;
            box.Location = new Point(24, 94);
            box.Size = new Size(572, 420);
            box.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            box.TabStop = false;
            box.Text = HostNewsText();
            Controls.Add(box);

            LinkLabel survey = new LinkLabel();
            survey.Text = HostLoc.T("问卷调查：https://v.wjx.cn/vm/YYHQQ9v.aspx");
            survey.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            survey.AutoSize = false;
            survey.Location = new Point(24, 532);
            survey.Size = new Size(458, 36);
            survey.TextAlign = ContentAlignment.MiddleLeft;
            survey.BackColor = Color.Transparent;
            survey.LinkColor = Color.FromArgb(40, 111, 177);
            survey.ActiveLinkColor = Color.FromArgb(27, 85, 143);
            survey.VisitedLinkColor = Color.FromArgb(40, 111, 177);
            survey.LinkBehavior = LinkBehavior.HoverUnderline;
            survey.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            survey.Click += delegate
            {
                try { Process.Start(new ProcessStartInfo("https://v.wjx.cn/vm/YYHQQ9v.aspx") { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show(this, HostLoc.F("无法打开问卷链接：{0}", ex.Message), HostLoc.T("问卷调查"), MessageBoxButtons.OK, MessageBoxIcon.Information); }
            };
            Controls.Add(survey);

            PillButton close = new PillButton();
            close.Text = HostLoc.T("关闭");
            close.Tag = "close";
            close.Location = new Point(496, 532);
            close.Size = new Size(100, 36);
            close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            close.DialogResult = DialogResult.OK;
            close.Click += delegate { Close(); };
            Controls.Add(close);
            CancelButton = close;
            KeyDown += delegate (object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) { e.Handled = true; Close(); }
            };
            HostLoc.Apply(this);
        }

        const string CurrentHostVersion = "1.6.1";
        const string UpdateManifestApi = "https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main";
        const string UpdateManifestMirrorCdn = "https://cdn.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json";
        const string UpdateManifestMirrorRaw = "https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json";
        const string UpdateReleasesUrl = "https://github.com/Okbackv/Solstice-UNO/releases/latest";

        async Task CheckForUpdatesAsync(LinkLabel trigger)
        {
            trigger.Enabled = false;
            string previous = trigger.Text;
            trigger.Text = HostLoc.T("检查中…");
            try
            {
                try { ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12; } catch { /* keep system default */ }
                string latestHost = null;
                string releaseTag = null;
                string overrideUrl = Environment.GetEnvironmentVariable("SOLSTICE_UPDATE_MANIFEST_URL");
                List<string> sourceUrls = new List<string>();
                bool overrideSet = !string.IsNullOrWhiteSpace(overrideUrl);
                if (overrideSet)
                {
                    Uri parsedUri;
                    if (!Uri.TryCreate(overrideUrl.Trim(), UriKind.Absolute, out parsedUri) || (parsedUri.Scheme != Uri.UriSchemeHttps && parsedUri.Scheme != Uri.UriSchemeHttp))
                        throw new Exception(HostLoc.T("SOLSTICE_UPDATE_MANIFEST_URL 不是有效的 HTTP(S) 地址。"));
                    sourceUrls.Add(parsedUri.AbsoluteUri);
                }
                else
                {
                    sourceUrls.Add(UpdateManifestApi);
                }
                string fallbackEnv = Environment.GetEnvironmentVariable("SOLSTICE_UPDATE_MANIFEST_FALLBACKS");
                if (!string.IsNullOrWhiteSpace(fallbackEnv))
                {
                    string[] fallbackParts = fallbackEnv.Split(new char[] { ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string rawFallback in fallbackParts)
                    {
                        Uri parsedFallback;
                        if (!Uri.TryCreate(rawFallback.Trim(), UriKind.Absolute, out parsedFallback) || (parsedFallback.Scheme != Uri.UriSchemeHttps && parsedFallback.Scheme != Uri.UriSchemeHttp))
                            throw new Exception(HostLoc.T("SOLSTICE_UPDATE_MANIFEST_URL 不是有效的 HTTP(S) 地址。"));
                        sourceUrls.Add(parsedFallback.AbsoluteUri);
                    }
                }
                else if (!overrideSet)
                {
                    string bust = "?t=" + DateTime.UtcNow.Ticks;
                    sourceUrls.Add(UpdateManifestMirrorCdn + bust);
                    sourceUrls.Add(UpdateManifestMirrorRaw + bust);
                }
                Exception lastError = null;
                using (HttpClient http = new HttpClient())
                {
                    http.Timeout = TimeSpan.FromSeconds(12);
                    http.DefaultRequestHeaders.UserAgent.ParseAdd("SolsticeLanHost/" + CurrentHostVersion);
                    http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
                    http.DefaultRequestHeaders.Accept.ParseAdd("application/json");
                    foreach (string sourceUrl in sourceUrls)
                    {
                        try
                        {
                            using (HttpResponseMessage res = await http.GetAsync(sourceUrl))
                            {
                                if (!res.IsSuccessStatusCode) throw new Exception(HostLoc.F("GitHub 返回 HTTP {0}", (int)res.StatusCode));
                                string body = await res.Content.ReadAsStringAsync();
                                JavaScriptSerializer ser = new JavaScriptSerializer();
                                Dictionary<string, object> outer = ser.Deserialize<Dictionary<string, object>>(body);
                                Dictionary<string, object> manifest = outer;
                                object directHost;
                                if (outer == null || !outer.TryGetValue("host", out directHost) || !(directHost is Dictionary<string, object>))
                                {
                                    object contentObj;
                                    if (outer == null || !outer.TryGetValue("content", out contentObj) || contentObj == null) throw new Exception(HostLoc.T("返回的版本清单格式不正确。"));
                                    string b64 = Convert.ToString(contentObj).Replace("\n", "").Replace("\r", "").Replace(" ", "");
                                    string manifestText = Encoding.UTF8.GetString(Convert.FromBase64String(b64));
                                    manifest = ser.Deserialize<Dictionary<string, object>>(manifestText);
                                }
                                Dictionary<string, object> host = manifest == null ? null : manifest["host"] as Dictionary<string, object>;
                                if (host == null || host["version"] == null) throw new Exception(HostLoc.T("版本清单缺少 host 信息。"));
                                latestHost = Convert.ToString(host["version"]);
                                releaseTag = manifest["releaseTag"] == null ? "" : Convert.ToString(manifest["releaseTag"]);
                                lastError = null;
                                break;
                            }
                        }
                        catch (Exception sourceError)
                        {
                            lastError = sourceError;
                        }
                    }
                }
                if (latestHost == null) throw lastError ?? new Exception(HostLoc.T("返回的版本清单格式不正确。"));
                if (CompareVersions(latestHost, CurrentHostVersion) <= 0)
                {
                    MessageBox.Show(this, HostLoc.F("当前已是最新版本（Solstice LAN Host v{0}）。", CurrentHostVersion), HostLoc.T("检查更新"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string url = UpdateReleasesUrl;
                    if (!string.IsNullOrEmpty(releaseTag) && Regex.IsMatch(releaseTag, @"^[0-9A-Za-z._-]+$"))
                        url = "https://github.com/Okbackv/Solstice-UNO/releases/tag/" + releaseTag;
                    DialogResult go = MessageBox.Show(this, HostLoc.F("发现新版本 Solstice LAN Host v{0}！\n\n是否打开 GitHub Releases 页面查看并下载？", latestHost), HostLoc.T("检查更新"), MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (go == DialogResult.Yes) Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, HostLoc.F("暂时无法检查更新，请稍后再试。\n\n{0}", ex.Message), HostLoc.T("检查更新"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed) { trigger.Text = previous; trigger.Enabled = true; }
            }
        }

        static int[] ParseVersion(string version)
        {
            string s = (version ?? "").Trim().TrimStart('v', 'V');
            int end = 0;
            while (end < s.Length && (char.IsDigit(s[end]) || s[end] == '.')) end++;
            string[] parts = s.Substring(0, end).Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> nums = new List<int>();
            foreach (string part in parts)
            {
                int n;
                nums.Add(int.TryParse(part, out n) ? n : 0);
            }
            if (nums.Count == 0) nums.Add(0);
            return nums.ToArray();
        }

        public static int CompareVersions(string a, string b)
        {
            int[] pa = ParseVersion(a), pb = ParseVersion(b);
            int len = Math.Max(pa.Length, pb.Length);
            for (int i = 0; i < len; i++)
            {
                int x = i < pa.Length ? pa[i] : 0, y = i < pb.Length ? pb[i] : 0;
                if (x != y) return x > y ? 1 : -1;
            }
            return 0;
        }

        static string HostNewsText()
        {
            if (HostLoc.Current == "en")
            {
                return string.Join(Environment.NewLine, new string[] {
                    "v1.6.1 · Update-check fallback", "",
                    "• Fixed update checks failing when GitHub's anonymous API is rate-limited (HTTP 403) or unreachable. The host still tries the GitHub Contents API first, then automatically reads the official version.json from the jsDelivr CDN and raw.githubusercontent.com. SOLSTICE_UPDATE_MANIFEST_URL still overrides the source list.",
                    "• Check for updates still runs only when clicked; no automatic polling, download, installation or execution. Companion game v1.10.1 adds the same fallback for its Releases API. Versions are now 1.6.1 / 1.10.1.", "",
                    "v1.6.0", "",
                    "• English and Japanese interfaces added: switch at any time with 中文 / EN / 日本語 near the title. The choice is remembered; the main window, dialogs, activity log, status hints, What's new text and update checks are all trilingual.",
                    "• Works with Solstice UNO v1.10.0: Hotseat (2–4 players sharing one device with turn-by-turn privacy covers) and full gamepad support (menus, cards, draw, UNO, rulebook and settings).",
                    "• Keeps the What's new window (Check for updates reads the public version.json on GitHub) and the survey link at the bottom. Version fields are now 1.6.0.", "",
                    "Earlier releases", "",
                    "v1.5.1",
                    "• Added Check for updates using GitHub's public version.json; supports SOLSTICE_UPDATE_MANIFEST_URL for mirrors and tests. Companion game v1.9.1 added its own update check.", "",
                    "v1.5.0",
                    "• Added the What's new window and survey link; forwarded resumeToken so briefly disconnected guests can return to their seats. Companion game v1.9.0 added two-line BGM / AUTHOR credits, reconnect grace with paused timers, and the return-to-waiting-room flow.", "",
                    "v1.4.1",
                    "• Versioned game filenames are accepted, including the legacy Solstice UNO.html; GUI startup picks the highest valid version beside the remembered file.", "",
                    "Note: this announcement text is built into the exe. Check for updates only contacts GitHub when you click it, and never downloads, installs or runs any file automatically."
                });
            }
            if (HostLoc.Current == "ja")
            {
                return string.Join(Environment.NewLine, new string[] {
                    "v1.6.1 · アップデート確認のフォールバック", "",
                    "• GitHub の匿名 API が制限（HTTP 403）されたり到達できない場合にアップデート確認が失敗する問題を修正しました。従来どおり GitHub Contents API を先に試し、失敗時は jsDelivr CDN と raw.githubusercontent.com の公式 version.json を自動的に読み込みます。SOLSTICE_UPDATE_MANIFEST_URL は引き続き取得先を上書きします。",
                    "• アップデート確認はクリック時のみ実行され、自動ポーリング・ダウンロード・インストール・実行は行いません。ゲーム v1.10.1 にも同じフォールバックを追加しました。バージョンは 1.6.1 / 1.10.1 です。", "",
                    "v1.6.0", "",
                    "• English / 日本語 インターフェースを追加：タイトル付近の「中文 · EN · 日本語」でいつでも切り替えられ、選択は記憶されます。メイン画面、ダイアログ、実行ログ、状態表示、更新情報、アップデート確認が 3 言語対応になりました。",
                    "• ゲーム v1.10.0 に対応：ホットシート（2–4 人が 1 台を共有し、手番ごとに受け渡し画面で手札を隠す）とゲームパッド完全対応（メニュー、カード、ドロー、UNO、ルールブック、設定）。",
                    "• 「更新情報」ウィンドウ（右上のアップデート確認は GitHub の公開 version.json を使用）と下部のアンケートリンクを維持。バージョンは 1.6.0 です。", "",
                    "過去の更新", "",
                    "v1.5.1",
                    "• GitHub の公開 version.json を使う「アップデートを確認」を追加。SOLSTICE_UPDATE_MANIFEST_URL でミラーやテストに対応。ゲーム v1.9.1 にも更新確認を追加。", "",
                    "v1.5.0",
                    "• 「更新情報」ウィンドウとアンケートリンクを追加。resumeToken を中継し、一時切断したゲストが元の席へ戻れるようにしました。ゲーム v1.9.0 では BGM / AUTHOR の 2 行クレジット、再接続猶予とタイマー停止、待機ルームへ戻る機能を追加。", "",
                    "v1.4.1",
                    "• バージョン付きゲームファイル名に対応（旧名 Solstice UNO.html も可）。GUI 起動時は記憶したフォルダーで最も新しい有効なバージョンを自動選択します。", "",
                    "注：この更新情報は exe に内蔵されています。「アップデートを確認」はクリック時のみ GitHub に接続し、ファイルの自動ダウンロード・インストール・実行は行いません。"
                });
            }
            return string.Join(Environment.NewLine, new string[] {
                "v1.6.1 · 更新检查回退",
                "",
                "• 修复 GitHub 匿名 API 触发频率限制（HTTP 403）或无法连接时房主程序检查更新只会失败的问题：仍先访问 GitHub Contents API，受限 / 失败后自动改读 jsDelivr CDN 与 raw.githubusercontent.com 上的官方 version.json；SOLSTICE_UPDATE_MANIFEST_URL 覆盖仍保持最高优先级。",
                "• 只有点击「检查更新」时才联网，不自动轮询、下载、安装或执行任何文件；配套游戏 v1.10.1 同步为 Releases API 加入相同回退。当前版本 1.6.1 / 1.10.1。",
                "",
                "v1.6.0",
                "",
                "• 新增 English / 日本語 界面：标题旁可用「中文 · EN · 日本語」随时切换并记住选择；主窗口、对话框、运行日志、状态提示、更新公告与检查更新全部支持三语。",
                "• 配套游戏升级到 v1.10.0：热座同屏（2–4 人共用一台设备，逐回合传递设备并由隐私遮罩隐藏手牌）与完整手柄支持（菜单导航、选牌出牌、摸牌、UNO、规则书、设置）。",
                "• 保留「更新公告」窗口（右上角可检查 GitHub 更新）与底部常驻问卷链接；版本字段同步为 1.6.0。",
                "",
                "往期更新",
                "",
                "v1.5.1",
                "• 新增「检查更新」：读取 GitHub 公开的 version.json 比较房主版本，可前往 Releases；支持 SOLSTICE_UPDATE_MANIFEST_URL 指向镜像 / 测试清单。配套游戏 v1.9.1 同步新增检查更新。",
                "",
                "v1.5.0",
                "• 新增「更新公告」窗口与底部常驻问卷链接；透传 resumeToken，支持客人短暂掉线后重连回原座位。",
                "• 配套游戏 v1.9.0：BGM / AUTHOR 双行彩色署名、更新公告与问卷链接、5 / 10 / 15 / 20 秒掉线重连等待及局内计时暂停、多人结算后返回等待房间。",
                "",
                "v1.4.1",
                "• 游戏 HTML 文件名可带版本号（旧名 Solstice UNO.html 仍可导入）；GUI 启动时自动挑选上次记住目录里版本号最高的合法游戏文件。",
                "",
                "说明：本公告正文随 exe 内置。点击「检查更新」时会联网读取 GitHub 上的公开版本信息，不自动下载、安装或执行任何文件。版本一致性由游戏 HTML 负责，房主 exe 只转发版本与消息。"
            });
        }
    }
}
