using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Procedural 2D sprite generator and cache for the arena, characters, and effects.
    /// </summary>
    public static class ProceduralSprites
    {
        private static Sprite arenaFloorSprite;
        private static Sprite pillarSprite;
        private static Sprite gateSprite;
        private static Sprite torchSprite;
        private static Sprite playerSprite;
        private static Sprite bowSprite;
        private static Sprite arrowSprite;
        private static Sprite velitesSprite;
        private static Sprite murmilloSprite;
        private static Sprite bruteSprite;
        private static Sprite healthPickupSprite;
        private static Sprite particleCircleSprite;
        private static Sprite ringSprite;
        private static Sprite solidSquareSprite;
        private static Sprite leftAlignedBarSprite;

        public static Sprite ArenaFloorSprite => arenaFloorSprite ??= CreateArenaFloorSprite();
        public static Sprite PillarSprite => pillarSprite ??= CreatePillarSprite();
        public static Sprite GateSprite => gateSprite ??= CreateGateSprite();
        public static Sprite TorchSprite => torchSprite ??= CreateTorchSprite();
        public static Sprite PlayerSprite => playerSprite ??= CreatePlayerSprite();
        public static Sprite BowSprite => bowSprite ??= CreateBowSprite();
        public static Sprite ArrowSprite => arrowSprite ??= CreateArrowSprite();
        public static Sprite HealthPickupSprite => healthPickupSprite ??= CreateHealthPickupSprite();
        public static Sprite ParticleCircleSprite => particleCircleSprite ??= CreateParticleCircleSprite();
        public static Sprite RingSprite => ringSprite ??= CreateRingSprite();
        public static Sprite SolidSquareSprite => solidSquareSprite ??= CreateSolidSprite(new Vector2(0.5f, 0.5f));
        public static Sprite LeftAlignedBarSprite => leftAlignedBarSprite ??= CreateSolidSprite(new Vector2(0f, 0.5f));

        public static Sprite GetEnemySprite(EnemyType type)
        {
            switch (type)
            {
                case EnemyType.Murmillo:
                    return murmilloSprite ??= CreateMurmilloSprite();
                case EnemyType.Brute:
                    return bruteSprite ??= CreateBruteSprite();
                default:
                    return velitesSprite ??= CreateVelitesSprite();
            }
        }

        private static Texture2D NewTex(int w, int h, FilterMode filter = FilterMode.Bilinear)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = filter;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color32 clear = new Color32(0, 0, 0, 0);
            Color32[] pixels = new Color32[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;
            tex.SetPixels32(pixels);
            return tex;
        }

        private static Sprite FinalizeSprite(Texture2D tex, float ppu, Vector2? pivot = null)
        {
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot ?? new Vector2(0.5f, 0.5f), ppu);
        }

        private static void DrawCircle(Texture2D tex, float cx, float cy, float radius, Color color)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - radius - 1));
            int maxX = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + radius + 1));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - radius - 1));
            int maxY = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + radius + 1));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    if (d <= radius)
                    {
                        float aa = Mathf.Clamp01((radius - d) * 1.4f);
                        BlendPixel(tex, x, y, new Color(color.r, color.g, color.b, color.a * aa));
                    }
                }
            }
        }

        private static void DrawRect(Texture2D tex, int x0, int y0, int w, int h, Color color)
        {
            int x1 = Mathf.Min(tex.width, x0 + w);
            int y1 = Mathf.Min(tex.height, y0 + h);
            for (int y = Mathf.Max(0, y0); y < y1; y++)
            {
                for (int x = Mathf.Max(0, x0); x < x1; x++)
                {
                    BlendPixel(tex, x, y, color);
                }
            }
        }

        private static void BlendPixel(Texture2D tex, int x, int y, Color src)
        {
            if (x < 0 || y < 0 || x >= tex.width || y >= tex.height) return;
            Color dst = tex.GetPixel(x, y);
            float outA = src.a + dst.a * (1f - src.a);
            if (outA <= 0.0001f) return;
            Color outC = new Color(
                (src.r * src.a + dst.r * dst.a * (1f - src.a)) / outA,
                (src.g * src.a + dst.g * dst.a * (1f - src.a)) / outA,
                (src.b * src.a + dst.b * dst.a * (1f - src.a)) / outA,
                outA
            );
            tex.SetPixel(x, y, outC);
        }

        private static Sprite CreateSolidSprite(Vector2 pivot)
        {
            var tex = NewTex(8, 8, FilterMode.Point);
            DrawRect(tex, 0, 0, 8, 8, Color.white);
            return FinalizeSprite(tex, 8f, pivot);
        }

        private static Sprite CreateParticleCircleSprite()
        {
            int s = 32;
            var tex = NewTex(s, s);
            float c = (s - 1) * 0.5f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Clamp01(1f - d * d);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            return FinalizeSprite(tex, 32f);
        }

        private static Sprite CreateRingSprite()
        {
            int s = 96;
            var tex = NewTex(s, s);
            float c = (s - 1) * 0.5f;
            float outer = c - 4f;
            float inner = c - 11f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    if (d >= inner && d <= outer)
                    {
                        float mid = (outer + inner) * 0.5f;
                        float halfW = (outer - inner) * 0.5f;
                        float a = Mathf.Clamp01(1f - Mathf.Abs(d - mid) / halfW);
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }

            return FinalizeSprite(tex, 64f);
        }

        private static Sprite CreateArenaFloorSprite()
        {
            int w = 512;
            int h = 368;
            var tex = NewTex(w, h);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float rx = w * 0.445f;
            float ry = h * 0.445f;

            Color sandBase = new Color(0.79f, 0.67f, 0.46f);
            Color sandDark = new Color(0.70f, 0.57f, 0.37f);
            Color stoneWall = new Color(0.56f, 0.50f, 0.42f);
            Color stoneOuter = new Color(0.36f, 0.31f, 0.27f);
            Color seatingDark = new Color(0.22f, 0.18f, 0.16f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - cx) / rx;
                    float ny = (y - cy) / ry;
                    float ell = Mathf.Sqrt(nx * nx + ny * ny);

                    float grain = Mathf.PerlinNoise(x * 0.085f, y * 0.085f);
                    float fine = Mathf.PerlinNoise(x * 0.28f + 17f, y * 0.28f + 9f);

                    if (ell <= 0.99f)
                    {
                        // Colosseum sand floor
                        Color c = Color.Lerp(sandDark, sandBase, 0.35f + grain * 0.45f + fine * 0.2f);

                        // Subtle concentric arena battle ring
                        if (Mathf.Abs(ell - 0.36f) < 0.015f || Mathf.Abs(ell - 0.72f) < 0.012f)
                        {
                            c = Color.Lerp(c, new Color(0.62f, 0.44f, 0.28f), 0.45f);
                        }

                        // Subtle crimson center emblem
                        if (ell < 0.08f)
                        {
                            c = Color.Lerp(c, new Color(0.60f, 0.20f, 0.16f), 0.32f);
                        }

                        // Soft wall shadow near perimeter
                        if (ell > 0.90f)
                        {
                            float shadow = (ell - 0.90f) / 0.09f;
                            c = Color.Lerp(c, new Color(0.45f, 0.35f, 0.24f), shadow * 0.55f);
                        }

                        tex.SetPixel(x, y, c);
                    }
                    else if (ell <= 1.07f)
                    {
                        // Inner travertine wall blocks
                        float angle = Mathf.Atan2(ny, nx);
                        bool mortar = Mathf.Abs(Mathf.Sin(angle * 24f)) < 0.06f;
                        Color c = Color.Lerp(stoneOuter, stoneWall, 0.5f + grain * 0.5f);
                        if (mortar) c *= 0.72f;
                        c.a = 1f;
                        tex.SetPixel(x, y, c);
                    }
                    else if (ell <= 1.24f)
                    {
                        // Colosseum stepped seating tiers
                        float tier = Mathf.Floor((ell - 1.07f) * 28f) % 2f;
                        Color c = tier < 0.5f ? stoneOuter : seatingDark;
                        c *= 0.85f + grain * 0.25f;
                        c.a = 1f;
                        tex.SetPixel(x, y, c);
                    }
                    else
                    {
                        tex.SetPixel(x, y, new Color(0.14f, 0.11f, 0.10f, 1f));
                    }
                }
            }

            // World arena width is 2 * ArenaHalfWidth (~27); ellipse inner width is w * 0.89 -> ppu ~ 16.88
            float ppu = (w * 0.89f) / (ArenaBuilder.ArenaHalfWidth * 2f);
            return FinalizeSprite(tex, ppu);
        }

        private static Sprite CreatePillarSprite()
        {
            int s = 96;
            var tex = NewTex(s, s);
            float c = s * 0.5f;

            // Ground drop shadow
            DrawCircle(tex, c + 4f, c - 4f, 38f, new Color(0.12f, 0.09f, 0.06f, 0.45f));
            // Stone plinth base
            DrawCircle(tex, c, c, 36f, new Color(0.55f, 0.50f, 0.43f));
            // Fluted marble ring
            DrawCircle(tex, c, c, 30f, new Color(0.82f, 0.78f, 0.70f));
            // Highlighted capital top
            DrawCircle(tex, c - 3f, c + 3f, 22f, new Color(0.92f, 0.89f, 0.82f));
            // Center bronze ornament
            DrawCircle(tex, c, c, 8f, new Color(0.68f, 0.52f, 0.24f));

            return FinalizeSprite(tex, 42f);
        }

        private static Sprite CreateGateSprite()
        {
            int w = 96;
            int h = 44;
            var tex = NewTex(w, h);

            // Dark archway recess
            DrawRect(tex, 6, 4, w - 12, h - 8, new Color(0.14f, 0.10f, 0.09f, 1f));
            // Stone frame posts
            DrawRect(tex, 0, 0, 12, h, new Color(0.54f, 0.48f, 0.40f, 1f));
            DrawRect(tex, w - 12, 0, 12, h, new Color(0.54f, 0.48f, 0.40f, 1f));
            DrawRect(tex, 0, h - 10, w, 10, new Color(0.62f, 0.56f, 0.47f, 1f));

            // Iron portcullis bars
            Color iron = new Color(0.32f, 0.30f, 0.31f, 1f);
            for (int x = 18; x < w - 16; x += 12)
            {
                DrawRect(tex, x, 6, 4, h - 16, iron);
            }

            DrawRect(tex, 12, h / 2 - 2, w - 24, 4, iron);
            return FinalizeSprite(tex, 32f);
        }

        private static Sprite CreateTorchSprite()
        {
            int s = 48;
            var tex = NewTex(s, s);
            float c = s * 0.5f;
            DrawCircle(tex, c, c, 21f, new Color(1f, 0.55f, 0.12f, 0.28f));
            DrawCircle(tex, c, c, 12f, new Color(0.34f, 0.26f, 0.20f, 1f));
            DrawCircle(tex, c, c, 8f, new Color(1f, 0.48f, 0.1f, 0.95f));
            DrawCircle(tex, c, c, 4.5f, new Color(1f, 0.92f, 0.5f, 1f));
            return FinalizeSprite(tex, 40f);
        }

        private static Sprite CreatePlayerSprite()
        {
            int s = 96;
            var tex = NewTex(s, s);
            float c = s * 0.5f;

            // Shadow
            DrawCircle(tex, c, c - 4f, 28f, new Color(0f, 0f, 0f, 0.28f));
            // Crimson Roman cape trailing behind (left)
            DrawCircle(tex, c - 14f, c, 20f, new Color(0.72f, 0.12f, 0.14f, 1f));
            DrawCircle(tex, c - 18f, c, 15f, new Color(0.58f, 0.09f, 0.11f, 1f));
            // Leather cuirass shoulders
            DrawCircle(tex, c, c + 15f, 12f, new Color(0.54f, 0.34f, 0.18f, 1f));
            DrawCircle(tex, c, c - 15f, 12f, new Color(0.54f, 0.34f, 0.18f, 1f));
            DrawCircle(tex, c, c, 20f, new Color(0.65f, 0.42f, 0.22f, 1f));
            // Gold chest trim
            DrawCircle(tex, c + 5f, c, 14f, new Color(0.86f, 0.68f, 0.24f, 1f));
            // Iron helmet & visor facing right (+X)
            DrawCircle(tex, c + 2f, c, 15f, new Color(0.76f, 0.78f, 0.82f, 1f));
            DrawCircle(tex, c + 6f, c, 10f, new Color(0.88f, 0.90f, 0.93f, 1f));
            // Red helmet crest
            DrawRect(tex, (int)(c - 10), (int)(c - 3), 22, 6, new Color(0.85f, 0.16f, 0.16f, 1f));

            return FinalizeSprite(tex, 64f);
        }

        private static Sprite CreateBowSprite()
        {
            int w = 64;
            int h = 96;
            var tex = NewTex(w, h);
            Color wood = new Color(0.52f, 0.30f, 0.12f, 1f);
            Color goldTip = new Color(0.92f, 0.74f, 0.24f, 1f);
            Color bowString = new Color(0.92f, 0.88f, 0.78f, 0.9f);

            // Bowstring vertical line on the left side of the arc
            DrawRect(tex, 18, 12, 2, h - 24, bowString);

            // Curved wooden bow limbs
            for (int y = 10; y <= h - 10; y++)
            {
                float t = (y - h * 0.5f) / (h * 0.4f); // -1 to 1
                float x = 44f - t * t * 24f;
                DrawCircle(tex, x, y, 3.6f, wood);
            }

            // Gold tips and center grip
            DrawCircle(tex, 20f, 12f, 4f, goldTip);
            DrawCircle(tex, 20f, h - 12f, 4f, goldTip);
            DrawCircle(tex, 44f, h * 0.5f, 4.8f, goldTip);

            return FinalizeSprite(tex, 68f);
        }

        private static Sprite CreateArrowSprite()
        {
            int w = 64;
            int h = 20;
            var tex = NewTex(w, h);
            int midY = h / 2;

            // Wooden shaft
            DrawRect(tex, 8, midY - 2, 40, 4, new Color(0.62f, 0.40f, 0.18f, 1f));

            // Fletching feathers (crimson & ivory)
            DrawRect(tex, 4, midY - 6, 12, 4, new Color(0.88f, 0.18f, 0.18f, 1f));
            DrawRect(tex, 4, midY + 2, 12, 4, new Color(0.95f, 0.92f, 0.84f, 1f));

            // Steel broadhead tip pointing right (+X)
            Color steel = new Color(0.88f, 0.91f, 0.95f, 1f);
            for (int dx = 0; dx < 16; dx++)
            {
                int halfH = Mathf.Max(1, Mathf.RoundToInt((1f - dx / 16f) * 6.5f));
                DrawRect(tex, 46 + dx, midY - halfH, 1, halfH * 2, steel);
            }

            return FinalizeSprite(tex, 64f);
        }

        private static Sprite CreateVelitesSprite()
        {
            int s = 84;
            var tex = NewTex(s, s);
            float c = s * 0.5f;

            DrawCircle(tex, c, c - 3f, 24f, new Color(0f, 0f, 0f, 0.28f));
            // Spear jutting forward right
            DrawRect(tex, (int)(c + 4), (int)(c + 10), 34, 4, new Color(0.54f, 0.35f, 0.16f, 1f));
            DrawRect(tex, (int)(c + 34), (int)(c + 8), 8, 8, new Color(0.86f, 0.90f, 0.94f, 1f));

            // Agile light tunic (ochre / rust)
            DrawCircle(tex, c, c + 12f, 10f, new Color(0.80f, 0.46f, 0.22f, 1f));
            DrawCircle(tex, c, c - 12f, 10f, new Color(0.80f, 0.46f, 0.22f, 1f));
            DrawCircle(tex, c, c, 17f, new Color(0.68f, 0.32f, 0.16f, 1f));

            // Wolf-pelt bronze cap
            DrawCircle(tex, c + 1f, c, 13f, new Color(0.76f, 0.56f, 0.28f, 1f));
            DrawCircle(tex, c + 4f, c, 8f, new Color(0.88f, 0.72f, 0.44f, 1f));

            return FinalizeSprite(tex, 64f);
        }

        private static Sprite CreateMurmilloSprite()
        {
            int s = 96;
            var tex = NewTex(s, s);
            float c = s * 0.5f;

            DrawCircle(tex, c, c - 4f, 29f, new Color(0f, 0f, 0f, 0.30f));

            // Heavy shoulders & armored torso
            DrawCircle(tex, c - 2f, c + 16f, 13f, new Color(0.42f, 0.44f, 0.48f, 1f));
            DrawCircle(tex, c - 2f, c - 16f, 13f, new Color(0.42f, 0.44f, 0.48f, 1f));
            DrawCircle(tex, c - 2f, c, 20f, new Color(0.56f, 0.22f, 0.18f, 1f));

            // Iconic Roman Scutum shield in front (+X)
            DrawRect(tex, (int)(c + 16), (int)(c - 26), 14, 52, new Color(0.76f, 0.12f, 0.12f, 1f));
            DrawRect(tex, (int)(c + 26), (int)(c - 26), 4, 52, new Color(0.90f, 0.74f, 0.24f, 1f));
            DrawCircle(tex, c + 24f, c, 6.5f, new Color(0.92f, 0.78f, 0.28f, 1f));

            // Steel Murmillo helmet + silver crest
            DrawCircle(tex, c, c, 15f, new Color(0.72f, 0.75f, 0.80f, 1f));
            DrawRect(tex, (int)(c - 10), (int)(c - 3), 22, 6, new Color(0.92f, 0.94f, 0.96f, 1f));

            return FinalizeSprite(tex, 64f);
        }

        private static Sprite CreateBruteSprite()
        {
            int s = 112;
            var tex = NewTex(s, s);
            float c = s * 0.5f;

            DrawCircle(tex, c, c - 5f, 36f, new Color(0f, 0f, 0f, 0.34f));

            // Heavy Gladius sword forward
            DrawRect(tex, (int)(c + 12), (int)(c - 24), 34, 8, new Color(0.84f, 0.88f, 0.92f, 1f));
            DrawRect(tex, (int)(c + 12), (int)(c - 28), 6, 16, new Color(0.88f, 0.68f, 0.20f, 1f));

            // Massive iron-plated shoulders
            DrawCircle(tex, c, c + 20f, 17f, new Color(0.28f, 0.26f, 0.30f, 1f));
            DrawCircle(tex, c, c - 20f, 17f, new Color(0.28f, 0.26f, 0.30f, 1f));
            DrawCircle(tex, c, c, 25f, new Color(0.40f, 0.12f, 0.14f, 1f));
            DrawCircle(tex, c, c, 19f, new Color(0.32f, 0.30f, 0.34f, 1f));

            // Gold-trimmed dark champion helm + bold crimson plume
            DrawCircle(tex, c + 3f, c, 17f, new Color(0.48f, 0.46f, 0.50f, 1f));
            DrawCircle(tex, c + 6f, c, 11f, new Color(0.86f, 0.66f, 0.20f, 1f));
            DrawRect(tex, (int)(c - 15), (int)(c - 5), 28, 10, new Color(0.92f, 0.12f, 0.12f, 1f));

            return FinalizeSprite(tex, 68f);
        }

        private static Sprite CreateHealthPickupSprite()
        {
            int s = 64;
            var tex = NewTex(s, s);
            float c = s * 0.5f;

            // Soft green healing aura
            DrawCircle(tex, c, c, 26f, new Color(0.3f, 0.95f, 0.45f, 0.26f));
            // Terracotta Roman amphora body
            DrawCircle(tex, c, c - 3f, 15f, new Color(0.76f, 0.34f, 0.18f, 1f));
            DrawRect(tex, (int)(c - 5), (int)(c + 8), 10, 10, new Color(0.82f, 0.42f, 0.22f, 1f));
            DrawRect(tex, (int)(c - 8), (int)(c + 16), 16, 4, new Color(0.90f, 0.72f, 0.28f, 1f));
            // Bright green healing cross
            DrawRect(tex, (int)(c - 3), (int)(c - 10), 6, 15, new Color(0.35f, 1f, 0.48f, 1f));
            DrawRect(tex, (int)(c - 8), (int)(c - 5), 16, 6, new Color(0.35f, 1f, 0.48f, 1f));

            return FinalizeSprite(tex, 56f);
        }
    }
}
