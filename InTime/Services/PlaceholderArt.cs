using System;

namespace InTime.Services
{
    /// <summary>
    /// Generates cover art for entries that have no image file on disk (the demo
    /// catalog). Writes an uncompressed 24-bit BMP by hand so it works on the
    /// background scan thread - WPF's RenderTargetBitmap needs a Dispatcher, and
    /// System.Drawing is not referenced by this project.
    /// </summary>
    public static class PlaceholderArt
    {
        public static byte[] CreateCover(string seed, int size = 240)
        {
            int hash = StableHash(seed ?? "");

            double hue = (hash & 0x3FF) / 1024.0 * 360.0;
            double spread = 25 + ((hash >> 10) & 0x3F);

            byte[] light = FromHsv(hue, 0.55, 0.90);
            byte[] dark = FromHsv((hue + spread) % 360.0, 0.75, 0.32);

            // Off-centre highlight so the tiles do not all look like the same gradient.
            double glowX = 0.25 + (((hash >> 16) & 0xFF) / 255.0) * 0.5;
            double glowY = 0.20 + (((hash >> 24) & 0x7F) / 127.0) * 0.4;

            return BuildBmp(size, light, dark, glowX, glowY);
        }

        private static byte[] BuildBmp(int size, byte[] light, byte[] dark, double glowX, double glowY)
        {
            int rowBytes = size * 3;
            int padding = (4 - (rowBytes % 4)) % 4;
            int stride = rowBytes + padding;
            int pixelBytes = stride * size;
            const int headerBytes = 54;

            byte[] bmp = new byte[headerBytes + pixelBytes];

            bmp[0] = (byte)'B';
            bmp[1] = (byte)'M';
            WriteInt32(bmp, 2, bmp.Length);
            WriteInt32(bmp, 10, headerBytes);   // pixel data offset
            WriteInt32(bmp, 14, 40);            // BITMAPINFOHEADER size
            WriteInt32(bmp, 18, size);          // width
            WriteInt32(bmp, 22, size);          // height (positive = bottom-up)
            bmp[26] = 1;                        // colour planes
            bmp[28] = 24;                       // bits per pixel
            WriteInt32(bmp, 34, pixelBytes);

            double last = size - 1;
            for (int y = 0; y < size; y++)
            {
                // BMP rows run bottom-up.
                int rowStart = headerBytes + (size - 1 - y) * stride;
                for (int x = 0; x < size; x++)
                {
                    double diagonal = (x + y) / (2.0 * last);

                    double dx = (x / last) - glowX;
                    double dy = (y / last) - glowY;
                    double glow = Math.Max(0.0, 1.0 - Math.Sqrt(dx * dx + dy * dy) * 1.9);
                    glow *= glow * 0.45;

                    double t = Clamp01(diagonal - glow);

                    int i = rowStart + x * 3;
                    bmp[i] = Mix(light[2], dark[2], t);   // blue
                    bmp[i + 1] = Mix(light[1], dark[1], t);   // green
                    bmp[i + 2] = Mix(light[0], dark[0], t);   // red
                }
            }
            return bmp;
        }

        private static byte Mix(byte from, byte to, double t)
        {
            return (byte)(from + (to - from) * t);
        }

        private static double Clamp01(double v)
        {
            return v < 0 ? 0 : (v > 1 ? 1 : v);
        }

        private static byte[] FromHsv(double hue, double saturation, double value)
        {
            double c = value * saturation;
            double h = hue / 60.0;
            double x = c * (1 - Math.Abs((h % 2) - 1));
            double m = value - c;

            double r, g, b;
            if (h < 1) { r = c; g = x; b = 0; }
            else if (h < 2) { r = x; g = c; b = 0; }
            else if (h < 3) { r = 0; g = c; b = x; }
            else if (h < 4) { r = 0; g = x; b = c; }
            else if (h < 5) { r = x; g = 0; b = c; }
            else { r = c; g = 0; b = x; }

            return new byte[]
            {
                (byte)Math.Round((r + m) * 255),
                (byte)Math.Round((g + m) * 255),
                (byte)Math.Round((b + m) * 255)
            };
        }

        private static void WriteInt32(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)(value & 0xFF);
            buffer[offset + 1] = (byte)((value >> 8) & 0xFF);
            buffer[offset + 2] = (byte)((value >> 16) & 0xFF);
            buffer[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        // String.GetHashCode differs between 32- and 64-bit CLRs; this does not,
        // so the same name always produces the same colours.
        private static int StableHash(string text)
        {
            unchecked
            {
                int hash = (int)2166136261;
                foreach (char c in text) hash = (hash ^ c) * 16777619;
                return hash & 0x7FFFFFFF;
            }
        }
    }
}
