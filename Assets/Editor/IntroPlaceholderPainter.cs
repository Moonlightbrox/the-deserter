using UnityEngine;

namespace TheDeserter.EditorTools
{
    /// <summary>
    /// Flat-color 16:9 stills in the game's ink, slate, olive, and amber palette.
    /// Hard edges only. The setup menu writes these into Assets/Art/Intro/Placeholders.
    /// </summary>
    public static class IntroPlaceholderPainter
    {
        public const int Width = 1920;
        public const int Height = 1080;

        public static byte[] PaintRoadPng()
        {
            return Encode(PaintRoad());
        }

        public static byte[] PaintCityPng()
        {
            return Encode(PaintCity());
        }

        public static byte[] PaintArrivalPng()
        {
            return Encode(PaintArrival());
        }

        public static byte[] PaintWhitePng()
        {
            var raster = new Raster(8, 8);
            raster.Fill(new Color32(255, 255, 255, 255));
            return Encode(raster);
        }

        static Raster PaintRoad()
        {
            var raster = new Raster(Width, Height);
            raster.Fill(IntroPalette.Ink);
            const int horizon = 460;
            Sky(raster, horizon);
            Mountain(raster, 780, 790, 460, 500, IntroPalette.SlateShadow);
            Mountain(raster, 1180, 830, 400, 500, IntroPalette.Charcoal);
            Mountain(raster, 1560, 760, 360, 490, IntroPalette.SlateShadow);
            Cloud(raster, 40, 860, 640, 70, IntroPalette.Slate);
            Cloud(raster, 520, 940, 780, 80, IntroPalette.SlateShadow);
            Cloud(raster, 1180, 820, 680, 64, IntroPalette.SlateMid);

            raster.FillQuad(0, 0, 360, 0, 500, 640, 0, 720, IntroPalette.OliveInk);
            raster.FillQuad(0, 120, 240, 40, 380, 560, 0, 660, IntroPalette.OliveDeep);

            Sea(raster, 1080, horizon, 210);
            Cypress(raster, 110, 430, 480);
            Cypress(raster, 200, 450, 580);
            Cypress(raster, 290, 410, 420);

            Building(raster, 1040, 430, 86, 160, IntroPalette.WallDark, 1);
            Building(raster, 1136, 430, 108, 240, IntroPalette.Stone, 2);
            Building(raster, 1254, 430, 76, 190, IntroPalette.Wall, 3);
            Building(raster, 1340, 430, 128, 300, IntroPalette.StoneDark, 4);
            Building(raster, 1478, 430, 96, 210, IntroPalette.WallDark, 5);
            Building(raster, 1584, 430, 84, 160, IntroPalette.Wall, 6);
            Building(raster, 1678, 430, 72, 130, IntroPalette.Charcoal, 7);
            Cypress(raster, 1230, 430, 260);
            Cypress(raster, 1560, 430, 220);

            Fog(raster, 448, 28, 110);
            Smoke(raster, 1480, 650);

            raster.FillQuad(0, 0, 920, 0, 1100, 450, 540, 450, IntroPalette.Road);
            raster.FillQuad(80, 0, 820, 0, 1040, 430, 620, 430, IntroPalette.RoadSheen);
            raster.FillQuad(900, 0, 990, 0, 1160, 450, 1088, 450, IntroPalette.StoneDark);
            raster.FillQuad(912, 8, 972, 8, 1144, 442, 1100, 442, IntroPalette.Stone);
            raster.HLine(540, 448, 560, IntroPalette.Ink, 3);

            for (int i = 0; i < 7; i++)
            {
                int y = 24 + i * 48;
                int x = 120 + i * 40;
                raster.FillRect(x, y, 90 - i * 6, 2, IntroPalette.SlateShadow);
            }

            Figure(raster, 470, 8, 400);
            return raster;
        }

        static Raster PaintCity()
        {
            var raster = new Raster(Width, Height);
            raster.Fill(IntroPalette.Ink);
            const int horizon = 250;
            Sky(raster, horizon);
            Mountain(raster, 420, 640, 520, 300, IntroPalette.SlateShadow);
            Mountain(raster, 980, 700, 480, 280, IntroPalette.Charcoal);
            Mountain(raster, 1500, 660, 500, 290, IntroPalette.SlateShadow);
            Cloud(raster, 0, 860, 720, 80, IntroPalette.Slate);
            Cloud(raster, 560, 930, 900, 90, IntroPalette.SlateShadow);
            Cloud(raster, 1280, 800, 600, 70, IntroPalette.SlateMid);

            Sea(raster, 1280, 300, 80);
            int baseY = 190;
            int[] xs = { 40, 180, 340, 520, 700, 860, 1040, 1220, 1400, 1560, 1720 };
            int[] ws = { 130, 150, 160, 170, 150, 160, 170, 160, 150, 140, 160 };
            int[] hs = { 280, 420, 360, 560, 480, 620, 440, 540, 380, 300, 240 };
            Color32[] walls =
            {
                IntroPalette.WallDark, IntroPalette.Stone, IntroPalette.Wall, IntroPalette.StoneDark,
                IntroPalette.Wall, IntroPalette.Charcoal, IntroPalette.Stone, IntroPalette.WallDark,
                IntroPalette.Wall, IntroPalette.StoneDark, IntroPalette.Charcoal,
            };
            for (int i = 0; i < xs.Length; i++)
                Building(raster, xs[i], baseY, ws[i], hs[i], walls[i], i + 3);

            Cypress(raster, 330, baseY, 340);
            Cypress(raster, 690, baseY, 280);
            Cypress(raster, 1210, baseY, 360);
            Cypress(raster, 1540, baseY, 240);

            Fog(raster, 200, 36, 120);
            Smoke(raster, 1180, 720);
            Smoke(raster, 860, 640);

            raster.FillRect(0, 0, Width, 200, IntroPalette.Road);
            raster.FillRect(0, 168, Width, 32, IntroPalette.RoadSheen);
            raster.HLine(0, 198, Width, IntroPalette.Ink, 4);
            for (int i = 0; i < 9; i++)
                raster.FillRect(80 + i * 200, 36 + (i % 3) * 28, 70, 2, IntroPalette.SlateShadow);

            Figure(raster, 960, 20, 110);
            return raster;
        }

        static Raster PaintArrival()
        {
            var raster = new Raster(Width, Height);
            raster.Fill(IntroPalette.SeaDeep);
            const int horizon = 390;
            Sky(raster, horizon);
            Cloud(raster, 40, 820, 620, 60, IntroPalette.SlateMid);
            Cloud(raster, 480, 920, 700, 70, IntroPalette.SlateShadow);
            Cloud(raster, 1200, 840, 640, 64, IntroPalette.Slate);

            // A narrow break of amber in the cloud mass, and its reflection.
            raster.FillQuad(1188, 1060, 1264, 1048, 1236, 690, 1172, 712, IntroPalette.AmberDeep);
            raster.FillQuad(1204, 1044, 1252, 1036, 1228, 730, 1188, 746, IntroPalette.Amber);

            Mountain(raster, 980, 620, 280, horizon, IntroPalette.Charcoal);
            Mountain(raster, 1280, 640, 240, horizon, IntroPalette.SlateShadow);
            Sea(raster, 0, horizon, 220);
            raster.FillRect(1208, 210, 14, 150, IntroPalette.AmberDeep);

            Building(raster, 860, horizon, 70, 120, IntroPalette.WallDark, 2);
            Building(raster, 940, horizon, 90, 170, IntroPalette.StoneDark, 5);
            Building(raster, 1040, horizon, 80, 140, IntroPalette.Wall, 8);
            Building(raster, 1130, horizon, 110, 190, IntroPalette.Charcoal, 4);
            Building(raster, 1250, horizon, 76, 130, IntroPalette.WallDark, 6);
            Cypress(raster, 1010, horizon, 200);
            Cypress(raster, 1210, horizon, 160);

            Fog(raster, horizon - 8, 28, 120);

            raster.FillRect(180, 80, 520, 28, IntroPalette.StoneDark);
            raster.FillRect(180, 108, 520, 16, IntroPalette.Stone);
            raster.FillRect(220, 0, 36, 124, IntroPalette.Ink);
            raster.FillRect(620, 0, 36, 124, IntroPalette.Ink);
            raster.HLine(180, 122, 520, IntroPalette.Ink, 3);

            Figure(raster, 430, 124, 250);
            return raster;
        }

        static void Sky(Raster raster, int horizon)
        {
            raster.FillRect(0, horizon, Width, Height - horizon, IntroPalette.SlateShadow);
            raster.FillRect(0, horizon, Width, 90, IntroPalette.Haze);
            raster.FillRect(0, horizon + 90, Width, 110, IntroPalette.SlateMid);
            raster.FillRect(0, horizon + 200, Width, 140, IntroPalette.Slate);
            raster.HLine(0, horizon, Width, IntroPalette.Ink, 2);
        }

        static void Sea(Raster raster, int x, int horizon, int depth)
        {
            raster.FillRect(x, horizon - depth, Width - x, depth, IntroPalette.SeaDeep);
            raster.FillRect(x, horizon - 26, Width - x, 26, IntroPalette.Sea);
            for (int i = 1; i <= 4; i++)
            {
                int y = horizon - 36 - i * 32;
                if (y > horizon - depth)
                    raster.HLine(x, y, Width - x, IntroPalette.Ink, 2);
            }
        }

        static void Mountain(Raster raster, int peakX, int peakY, int halfWidth, int baseY, Color32 color)
        {
            raster.FillTriangle(peakX, peakY + 10, peakX - halfWidth - 12, baseY, peakX + halfWidth + 8, baseY, IntroPalette.Ink);
            raster.FillTriangle(peakX, peakY, peakX - halfWidth, baseY, peakX + halfWidth, baseY, color);
        }

        static void Cloud(Raster raster, int x, int y, int w, int h, Color32 color)
        {
            raster.FillQuad(
                x + 22, y - 12,
                x + w + 14, y - 6,
                x + w - 16, y + h - 8,
                x + 30, y + h - 16,
                IntroPalette.Ink);
            raster.FillQuad(
                x, y,
                x + w, y + 4,
                x + (w * 3) / 4, y + h,
                x + w / 6, y + h - 6,
                color);
            raster.FillTriangle(
                x + w / 2, y + h + h / 2,
                x + w / 4, y + (h * 2) / 3,
                x + (w * 2) / 3, y + (h * 2) / 3,
                color);
        }

        static void Fog(Raster raster, int y, int height, byte alpha)
        {
            var color = IntroPalette.Haze;
            color.a = alpha;
            raster.BlendRect(0, y, Width, height, color);
        }

        static void Smoke(Raster raster, int x, int y)
        {
            raster.FillEllipse(x + 8, y - 10, 34, 16, IntroPalette.Ink);
            raster.FillEllipse(x, y, 32, 16, IntroPalette.AmberDeep);
            raster.FillEllipse(x + 36, y + 36, 46, 20, IntroPalette.Amber);
            raster.FillEllipse(x + 78, y + 74, 58, 22, IntroPalette.AmberDeep);
            raster.FillEllipse(x + 126, y + 112, 70, 24, IntroPalette.Amber);
            raster.FillEllipse(x + 180, y + 146, 84, 22, IntroPalette.AmberDeep);
        }

        static void Cypress(Raster raster, int x, int groundY, int height)
        {
            int trunk = Mathf.Max(10, height / 9);
            raster.FillRect(x - 4, groundY, 8, trunk, IntroPalette.Ink);
            int layers = 5;
            int step = height / layers;
            for (int i = 0; i < layers; i++)
            {
                float t = i / (float)(layers - 1);
                int half = Mathf.RoundToInt(Mathf.Lerp(height * 0.2f, height * 0.03f, t));
                int bottom = groundY + trunk / 2 + i * step - i * 8;
                int top = bottom + step + half / 2;
                raster.FillTriangle(x, top + 4, x - half - 4, bottom, x + half + 4, bottom, IntroPalette.Ink);
                raster.FillTriangle(x, top, x - half + 3, bottom + 4, x + half - 3, bottom + 4, IntroPalette.OliveInk);
            }
        }

        static void Building(Raster raster, int x, int y, int w, int h, Color32 wall, int salt)
        {
            raster.FillRect(x - 12, y - 10, w, h, IntroPalette.Ink);
            raster.FillRect(x, y, w, h, wall);
            raster.StrokeRect(x, y, w, h, IntroPalette.Ink, 3);
            raster.FillRect(x - 8, y + h, w + 14, 8, IntroPalette.Ink);

            const int winW = 8;
            const int winH = 14;
            const int gapX = 10;
            const int gapY = 12;
            if (w < 28 || h < 40)
                return;

            int row = 0;
            for (int wy = y + 16; wy + winH < y + h - 10; wy += winH + gapY, row++)
            {
                int col = 0;
                for (int wx = x + 12; wx + winW < x + w - 8; wx += winW + gapX, col++)
                {
                    bool lit = ((row * 13 + col * 7 + salt * 5) % 17) == 0;
                    raster.FillRect(wx, wy, winW, winH, lit ? IntroPalette.Amber : IntroPalette.Window);
                }
            }
        }

        static void Figure(Raster raster, int x, int footY, int height)
        {
            int head = Mathf.Max(14, height / 8);
            int leg = height / 5;
            int coat = height - head - leg;
            int legW = Mathf.Max(5, head / 3);
            int gap = Mathf.Max(3, head / 5);
            int hip = footY + leg;
            int shoulder = hip + coat;
            int hem = head * 2;
            int shoulderW = head + head / 2;

            raster.FillEllipse(x, footY + 2, head, Mathf.Max(3, head / 5), IntroPalette.Ink);
            raster.FillRect(x - gap - legW, footY, legW, leg, IntroPalette.Ink);
            raster.FillRect(x + gap, footY, legW, leg, IntroPalette.Ink);
            raster.FillRect(x - gap - legW - 2, footY, legW + 3, Mathf.Max(4, head / 5), IntroPalette.Ink);
            raster.FillRect(x + gap - 1, footY, legW + 3, Mathf.Max(4, head / 5), IntroPalette.Ink);

            raster.FillQuad(
                x - hem / 2 - 5, hip,
                x + hem / 2 + 5, hip,
                x + shoulderW / 2 + 5, shoulder,
                x - shoulderW / 2 - 5, shoulder,
                IntroPalette.Ink);
            raster.FillQuad(
                x - hem / 2, hip + 4,
                x + hem / 2, hip + 4,
                x + shoulderW / 2, shoulder - 2,
                x - shoulderW / 2, shoulder - 2,
                IntroPalette.Olive);
            raster.FillRect(x - 2, hip + 8, 4, Mathf.Max(4, coat - 16), IntroPalette.OliveDeep);

            int headY = shoulder + head / 2;
            raster.FillEllipse(x, headY, head / 2 + 2, head / 2 + 3, IntroPalette.Ink);
            raster.FillTriangle(
                x, headY + head / 2 + 6,
                x - head / 3, headY + head / 5,
                x + head / 3, headY + head / 5,
                IntroPalette.Ink);
        }

        static byte[] Encode(Raster raster)
        {
            Texture2D texture = raster.ToTexture();
            // ImageConversion is a static class in UnityEngine, not a namespace.
            // The texture stays readable: Apply is called with makeNoLongerReadable false.
            byte[] png = UnityEngine.ImageConversion.EncodeToPNG(texture);
            Object.DestroyImmediate(texture);
            return png;
        }

        sealed class Raster
        {
            public readonly int Width;
            public readonly int Height;
            readonly Color32[] pixels;

            public Raster(int width, int height)
            {
                Width = width;
                Height = height;
                pixels = new Color32[width * height];
            }

            public void Fill(Color32 color)
            {
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = color;
            }

            public void FillRect(int x, int y, int w, int h, Color32 color)
            {
                if (w <= 0 || h <= 0)
                    return;

                int x0 = x < 0 ? 0 : x;
                int y0 = y < 0 ? 0 : y;
                int x1 = x + w;
                int y1 = y + h;
                if (x1 > Width)
                    x1 = Width;
                if (y1 > Height)
                    y1 = Height;
                if (x0 >= x1 || y0 >= y1)
                    return;

                for (int py = y0; py < y1; py++)
                {
                    int row = py * Width;
                    for (int px = x0; px < x1; px++)
                        pixels[row + px] = color;
                }
            }

            public void BlendRect(int x, int y, int w, int h, Color32 color)
            {
                if (w <= 0 || h <= 0 || color.a == 0)
                    return;
                if (color.a == 255)
                {
                    FillRect(x, y, w, h, color);
                    return;
                }

                int x0 = x < 0 ? 0 : x;
                int y0 = y < 0 ? 0 : y;
                int x1 = x + w;
                int y1 = y + h;
                if (x1 > Width)
                    x1 = Width;
                if (y1 > Height)
                    y1 = Height;

                int srcA = color.a;
                int inv = 255 - srcA;
                for (int py = y0; py < y1; py++)
                {
                    int row = py * Width;
                    for (int px = x0; px < x1; px++)
                    {
                        Color32 dst = pixels[row + px];
                        pixels[row + px] = new Color32(
                            (byte)((color.r * srcA + dst.r * inv) / 255),
                            (byte)((color.g * srcA + dst.g * inv) / 255),
                            (byte)((color.b * srcA + dst.b * inv) / 255),
                            255);
                    }
                }
            }

            public void StrokeRect(int x, int y, int w, int h, Color32 color, int thickness)
            {
                if (thickness <= 0)
                    return;

                FillRect(x, y, w, thickness, color);
                FillRect(x, y + h - thickness, w, thickness, color);
                FillRect(x, y, thickness, h, color);
                FillRect(x + w - thickness, y, thickness, h, color);
            }

            public void HLine(int x, int y, int length, Color32 color, int thickness)
            {
                FillRect(x, y, length, thickness, color);
            }

            public void FillTriangle(int x0, int y0, int x1, int y1, int x2, int y2, Color32 color)
            {
                if (y1 < y0)
                {
                    Swap(ref x0, ref x1);
                    Swap(ref y0, ref y1);
                }

                if (y2 < y0)
                {
                    Swap(ref x0, ref x2);
                    Swap(ref y0, ref y2);
                }

                if (y2 < y1)
                {
                    Swap(ref x1, ref x2);
                    Swap(ref y1, ref y2);
                }

                int yStart = y0 < 0 ? 0 : y0;
                int yEnd = y2 >= Height ? Height - 1 : y2;
                for (int y = yStart; y <= yEnd; y++)
                {
                    int xLong = Lerp(y, y0, y2, x0, x2);
                    int xEdge;
                    if (y < y1)
                        xEdge = Lerp(y, y0, y1, x0, x1);
                    else if (y2 == y1)
                        xEdge = x1;
                    else
                        xEdge = Lerp(y, y1, y2, x1, x2);

                    HSpan(xLong, xEdge, y, color);
                }
            }

            public void FillQuad(int x0, int y0, int x1, int y1, int x2, int y2, int x3, int y3, Color32 color)
            {
                FillTriangle(x0, y0, x1, y1, x2, y2, color);
                FillTriangle(x0, y0, x2, y2, x3, y3, color);
            }

            public void FillEllipse(int cx, int cy, int rx, int ry, Color32 color)
            {
                if (rx <= 0 || ry <= 0)
                    return;

                int minX = Mathf.Max(0, cx - rx);
                int maxX = Mathf.Min(Width - 1, cx + rx);
                int minY = Mathf.Max(0, cy - ry);
                int maxY = Mathf.Min(Height - 1, cy + ry);
                long rx2 = (long)rx * rx;
                long ry2 = (long)ry * ry;
                long limit = rx2 * ry2;
                for (int y = minY; y <= maxY; y++)
                {
                    long dy = y - cy;
                    long dyTerm = dy * dy * rx2;
                    int row = y * Width;
                    for (int x = minX; x <= maxX; x++)
                    {
                        long dx = x - cx;
                        if (dx * dx * ry2 + dyTerm <= limit)
                            pixels[row + x] = color;
                    }
                }
            }

            public Texture2D ToTexture()
            {
                var texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                };
                texture.SetPixels32(pixels);
                texture.Apply(false, false);
                return texture;
            }

            void HSpan(int x0, int x1, int y, Color32 color)
            {
                if ((uint)y >= (uint)Height)
                    return;
                if (x0 > x1)
                {
                    int swap = x0;
                    x0 = x1;
                    x1 = swap;
                }

                if (x0 < 0)
                    x0 = 0;
                if (x1 >= Width)
                    x1 = Width - 1;
                if (x0 > x1)
                    return;

                int row = y * Width;
                for (int x = x0; x <= x1; x++)
                    pixels[row + x] = color;
            }

            static int Lerp(int y, int y0, int y1, int x0, int x1)
            {
                if (y1 == y0)
                    return x0;

                return x0 + (int)(((long)(x1 - x0) * (y - y0)) / (y1 - y0));
            }

            static void Swap(ref int a, ref int b)
            {
                int swap = a;
                a = b;
                b = swap;
            }
        }
    }

    public static class IntroPalette
    {
        public static readonly Color32 Ink = new Color32(14, 16, 18, 255);
        public static readonly Color32 Charcoal = new Color32(32, 36, 42, 255);
        public static readonly Color32 SlateShadow = new Color32(48, 56, 64, 255);
        public static readonly Color32 Slate = new Color32(74, 86, 96, 255);
        public static readonly Color32 SlateMid = new Color32(112, 124, 134, 255);
        public static readonly Color32 Haze = new Color32(176, 184, 188, 255);
        public static readonly Color32 Olive = new Color32(92, 96, 52, 255);
        public static readonly Color32 OliveDeep = new Color32(58, 62, 34, 255);
        public static readonly Color32 OliveInk = new Color32(28, 32, 18, 255);
        public static readonly Color32 Sea = new Color32(70, 96, 112, 255);
        public static readonly Color32 SeaDeep = new Color32(36, 54, 66, 255);
        public static readonly Color32 Stone = new Color32(122, 116, 104, 255);
        public static readonly Color32 StoneDark = new Color32(78, 74, 66, 255);
        public static readonly Color32 Wall = new Color32(96, 100, 92, 255);
        public static readonly Color32 WallDark = new Color32(62, 68, 66, 255);
        public static readonly Color32 Amber = new Color32(198, 122, 64, 255);
        public static readonly Color32 AmberDeep = new Color32(148, 76, 38, 255);
        public static readonly Color32 Bone = new Color32(230, 224, 210, 255);
        public static readonly Color32 BoneDim = new Color32(176, 170, 158, 255);
        public static readonly Color32 Road = new Color32(24, 28, 32, 255);
        public static readonly Color32 RoadSheen = new Color32(42, 50, 56, 255);
        public static readonly Color32 Window = new Color32(16, 18, 20, 255);

        public static Color Ui(Color32 color, float alpha = 1f)
        {
            return new Color(color.r / 255f, color.g / 255f, color.b / 255f, alpha);
        }
    }
}
