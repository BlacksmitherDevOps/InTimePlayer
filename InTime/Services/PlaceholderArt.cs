using System;
using System.IO;
using System.IO.Compression;

namespace InTime.Services
{
    /// <summary>
    /// Generates cover art for entries that have no image file on disk (the demo
    /// catalog). Encodes a PNG by hand so it works on the background scan thread -
    /// WPF's RenderTargetBitmap needs a Dispatcher, and System.Drawing is not
    /// referenced by this project.
    ///
    /// PNG rather than BMP because the catalog produces a couple of hundred covers
    /// and these gradients compress to a few KB each instead of ~170 KB raw.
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

            return BuildPng(size, light, dark, glowX, glowY);
        }

        private static byte[] BuildPng(int size, byte[] light, byte[] dark, double glowX, double glowY)
        {
            // One filter byte then RGB triples, per PNG scanline.
            int stride = size * 3;
            byte[] raw = new byte[(stride + 1) * size];

            double last = size - 1;
            for (int y = 0; y < size; y++)
            {
                int rowStart = y * (stride + 1);
                raw[rowStart] = 1;              // filter type 1 (Sub)

                byte prevR = 0, prevG = 0, prevB = 0;
                for (int x = 0; x < size; x++)
                {
                    double diagonal = (x + y) / (2.0 * last);

                    double dx = (x / last) - glowX;
                    double dy = (y / last) - glowY;
                    double glow = Math.Max(0.0, 1.0 - Math.Sqrt(dx * dx + dy * dy) * 1.9);
                    glow *= glow * 0.45;

                    double t = Clamp01(diagonal - glow);

                    byte r = Mix(light[0], dark[0], t);
                    byte g = Mix(light[1], dark[1], t);
                    byte b = Mix(light[2], dark[2], t);

                    // Sub filter stores the difference from the pixel to the left,
                    // which flattens a gradient into near-constant bytes.
                    int i = rowStart + 1 + x * 3;
                    raw[i] = (byte)(r - prevR);
                    raw[i + 1] = (byte)(g - prevG);
                    raw[i + 2] = (byte)(b - prevB);

                    prevR = r; prevG = g; prevB = b;
                }
            }

            byte[] ihdr = new byte[13];
            WriteInt32BE(ihdr, 0, size);
            WriteInt32BE(ihdr, 4, size);
            ihdr[8] = 8;    // bit depth
            ihdr[9] = 2;    // colour type: truecolour RGB
            ihdr[10] = 0;   // compression: deflate
            ihdr[11] = 0;   // filter method 0
            ihdr[12] = 0;   // no interlace

            using (MemoryStream png = new MemoryStream())
            {
                png.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, 0, 8);
                WriteChunk(png, "IHDR", ihdr);
                WriteChunk(png, "IDAT", ZlibCompress(raw));
                WriteChunk(png, "IEND", new byte[0]);
                return png.ToArray();
            }
        }

        // DeflateStream emits a bare deflate stream; PNG wants it wrapped in zlib.
        private static byte[] ZlibCompress(byte[] data)
        {
            using (MemoryStream output = new MemoryStream())
            {
                output.WriteByte(0x78);     // CMF: deflate, 32K window
                output.WriteByte(0x01);     // FLG: no preset dictionary, (0x7801 % 31 == 0)

                using (DeflateStream deflate = new DeflateStream(output, CompressionMode.Compress, true))
                {
                    deflate.Write(data, 0, data.Length);
                }

                uint adler = Adler32(data);
                output.WriteByte((byte)(adler >> 24));
                output.WriteByte((byte)(adler >> 16));
                output.WriteByte((byte)(adler >> 8));
                output.WriteByte((byte)adler);
                return output.ToArray();
            }
        }

        private static void WriteChunk(Stream stream, string type, byte[] data)
        {
            byte[] header = new byte[4];
            WriteInt32BE(header, 0, data.Length);
            stream.Write(header, 0, 4);

            byte[] typeAndData = new byte[4 + data.Length];
            for (int i = 0; i < 4; i++) typeAndData[i] = (byte)type[i];
            Buffer.BlockCopy(data, 0, typeAndData, 4, data.Length);
            stream.Write(typeAndData, 0, typeAndData.Length);

            byte[] crc = new byte[4];
            WriteInt32BE(crc, 0, unchecked((int)Crc32(typeAndData)));
            stream.Write(crc, 0, 4);
        }

        private static uint Adler32(byte[] data)
        {
            uint a = 1, b = 0;
            foreach (byte value in data)
            {
                a = (a + value) % 65521;
                b = (b + a) % 65521;
            }
            return (b << 16) | a;
        }

        private static readonly uint[] CrcTable = BuildCrcTable();

        private static uint[] BuildCrcTable()
        {
            uint[] table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                {
                    c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                }
                table[n] = c;
            }
            return table;
        }

        private static uint Crc32(byte[] data)
        {
            uint c = 0xFFFFFFFFu;
            foreach (byte value in data) c = CrcTable[(c ^ value) & 0xFF] ^ (c >> 8);
            return c ^ 0xFFFFFFFFu;
        }

        private static void WriteInt32BE(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)((value >> 24) & 0xFF);
            buffer[offset + 1] = (byte)((value >> 16) & 0xFF);
            buffer[offset + 2] = (byte)((value >> 8) & 0xFF);
            buffer[offset + 3] = (byte)(value & 0xFF);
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
