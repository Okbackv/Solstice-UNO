// Draws the Solstice LAN Host application icon with System.Drawing (no external assets / no image model).
// Build: csc /target:exe /r:System.Drawing.dll /out:IconGen.exe IconGen.cs   (run: IconGen.exe <output.ico>)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

static class IconGen
{
    static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        GraphicsPath p = new GraphicsPath();
        float d = radius * 2f;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        p.AddArc(r.X, r.Y, d, d, 180f, 90f);
        p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
        p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
        p.CloseFigure();
        return p;
    }

    static void Main(string[] args)
    {
        string output = args.Length > 0 ? args[0] : "solstice-icon.ico";
        int[] sizes = new int[] { 16, 24, 32, 48, 64, 128, 256 };
        List<byte[]> frames = new List<byte[]>();
        foreach (int size in sizes) frames.Add(Render(size));
        using (FileStream fs = File.Create(output))
        using (BinaryWriter w = new BinaryWriter(fs))
        {
            w.Write((ushort)0);
            w.Write((ushort)1);
            w.Write((ushort)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                byte dim = (byte)(sizes[i] >= 256 ? 0 : sizes[i]);
                w.Write(dim);
                w.Write(dim);
                w.Write((byte)0);
                w.Write((byte)0);
                w.Write((ushort)1);
                w.Write((ushort)32);
                w.Write((uint)frames[i].Length);
                w.Write((uint)offset);
                offset += frames[i].Length;
            }
            foreach (byte[] f in frames) w.Write(f);
        }
        Console.WriteLine("Wrote " + output);
    }

    static byte[] Render(int size)
    {
        using (Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                float k = size / 256f;

                // soft blue app tile
                RectangleF tile = new RectangleF(10 * k, 10 * k, 236 * k, 236 * k);
                using (GraphicsPath tp = RoundRect(tile, 60 * k))
                {
                    ColorBlend blend = new ColorBlend();
                    blend.Colors = new Color[] { Color.FromArgb(255, 146, 214, 255), Color.FromArgb(255, 90, 172, 242), Color.FromArgb(255, 58, 124, 204) };
                    blend.Positions = new float[] { 0f, 0.52f, 1f };
                    using (LinearGradientBrush lb = new LinearGradientBrush(new PointF(30 * k, 18 * k), new PointF(226 * k, 242 * k), Color.FromArgb(146, 214, 255), Color.FromArgb(58, 124, 204)))
                    {
                        lb.InterpolationColors = blend;
                        g.FillPath(lb, tp);
                    }
                    using (Pen pen = new Pen(Color.FromArgb(135, 255, 255, 255), Math.Max(1f, 3f * k))) g.DrawPath(pen, tp);
                }
                using (SolidBrush hi = new SolidBrush(Color.FromArgb(30, 255, 255, 255))) g.FillEllipse(hi, 26 * k, 4 * k, 190 * k, 100 * k);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(185, 255, 255, 255)))
                {
                    g.FillEllipse(sb, 203 * k, 48 * k, 11 * k, 11 * k);
                    g.FillEllipse(sb, 218 * k, 72 * k, 5 * k, 5 * k);
                }

                // back card, tilted left
                GraphicsState st = g.Save();
                g.TranslateTransform(132 * k, 130 * k);
                g.RotateTransform(-15f);
                using (GraphicsPath p1 = RoundRect(new RectangleF(-52 * k, -74 * k, 104 * k, 148 * k), 16 * k))
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(155, 255, 255, 255))) g.FillPath(b, p1);
                    using (Pen p = new Pen(Color.FromArgb(175, 255, 255, 255), Math.Max(1f, 2.2f * k))) g.DrawPath(p, p1);
                }
                g.Restore(st);

                // front card, tilted right, white with blue sun medallion
                st = g.Save();
                g.TranslateTransform(126 * k, 132 * k);
                g.RotateTransform(7f);
                using (GraphicsPath p2 = RoundRect(new RectangleF(-48 * k, -69 * k, 96 * k, 138 * k), 15 * k))
                {
                    using (SolidBrush sh = new SolidBrush(Color.FromArgb(55, 20, 70, 120)))
                    {
                        GraphicsState s2 = g.Save();
                        g.TranslateTransform(2 * k, 5 * k);
                        g.FillPath(sh, p2);
                        g.Restore(s2);
                    }
                    using (SolidBrush b = new SolidBrush(Color.White)) g.FillPath(b, p2);
                    using (Pen p = new Pen(Color.FromArgb(255, 205, 229, 250), Math.Max(1f, 2.4f * k))) g.DrawPath(p, p2);
                }
                using (GraphicsPath med = new GraphicsPath())
                {
                    med.AddEllipse(-31 * k, -34 * k, 62 * k, 62 * k);
                    using (LinearGradientBrush mb = new LinearGradientBrush(new PointF(-25 * k, -30 * k), new PointF(25 * k, 28 * k), Color.FromArgb(119, 192, 250), Color.FromArgb(61, 129, 207))) g.FillPath(mb, med);
                    using (Pen mp = new Pen(Color.FromArgb(220, 255, 255, 255), Math.Max(1f, 2.2f * k))) g.DrawPath(mp, med);
                }
                using (Pen ray = new Pen(Color.White, Math.Max(1.25f, 4.4f * k)))
                {
                    ray.StartCap = LineCap.Round;
                    ray.EndCap = LineCap.Round;
                    for (int i = 0; i < 8; i++)
                    {
                        double a = i * Math.PI / 4.0;
                        float x1 = (float)(Math.Cos(a) * 12.5 * k);
                        float y1 = -3f * k + (float)(Math.Sin(a) * 12.5 * k);
                        float x2 = (float)(Math.Cos(a) * 20 * k);
                        float y2 = -3f * k + (float)(Math.Sin(a) * 20 * k);
                        g.DrawLine(ray, x1, y1, x2, y2);
                    }
                }
                using (SolidBrush sun = new SolidBrush(Color.White)) g.FillEllipse(sun, -8.3f * k, -11.3f * k, 16.6f * k, 16.6f * k);
                float[] xs = new float[] { -21 * k, 0, 21 * k };
                Color[] cs = new Color[] { Color.FromArgb(241, 112, 118), Color.FromArgb(244, 194, 82), Color.FromArgb(77, 182, 158) };
                for (int i = 0; i < 3; i++)
                {
                    using (SolidBrush dot = new SolidBrush(cs[i])) g.FillEllipse(dot, xs[i] - 4.2f * k, 41 * k, 8.4f * k, 8.4f * k);
                }
                g.Restore(st);

                // small highlights
                using (SolidBrush shine = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
                {
                    g.FillEllipse(shine, 48 * k, 52 * k, 7 * k, 7 * k);
                    g.FillEllipse(shine, 60 * k, 40 * k, 3.5f * k, 3.5f * k);
                }
            }
            return ToDib(bmp);
        }
    }

    // Classic 32-bpp icon DIB (bottom-up BGRA + AND mask) so csc.exe and System.Drawing.Icon can read it.
    static byte[] ToDib(Bitmap bmp)
    {
        int w = bmp.Width, h = bmp.Height;
        int maskStride = ((w + 31) / 32) * 4;
        int pixelBytes = w * h * 4;
        using (MemoryStream ms = new MemoryStream())
        using (BinaryWriter bw = new BinaryWriter(ms))
        {
            bw.Write((uint)40);
            bw.Write(w);
            bw.Write(h * 2);
            bw.Write((ushort)1);
            bw.Write((ushort)32);
            bw.Write((uint)0);
            bw.Write((uint)pixelBytes);
            bw.Write(0);
            bw.Write(0);
            bw.Write((uint)0);
            bw.Write((uint)0);
            for (int y = h - 1; y >= 0; y--)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    bw.Write(c.B);
                    bw.Write(c.G);
                    bw.Write(c.R);
                    bw.Write(c.A);
                }
            }
            for (int y = h - 1; y >= 0; y--)
            {
                byte[] row = new byte[maskStride];
                for (int x = 0; x < w; x++)
                {
                    if (bmp.GetPixel(x, y).A == 0) row[x / 8] |= (byte)(0x80 >> (x % 8));
                }
                bw.Write(row);
            }
            return ms.ToArray();
        }
    }
}
