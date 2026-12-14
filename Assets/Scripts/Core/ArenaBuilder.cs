using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Constructs the Roman Colosseum arena floor, oval stone perimeter colliders,
    /// four enemy spawn gates, tactical marble cover pillars, and flickering torches.
    /// </summary>
    public class ArenaBuilder : MonoBehaviour
    {
        public const float ArenaHalfWidth = 13.5f;
        public const float ArenaHalfHeight = 9.5f;

        public static Vector3[] GetGateSpawnPositions()
        {
            return new[]
            {
                new Vector3(ArenaHalfWidth - 1.2f, 0f, 0f),
                new Vector3(-(ArenaHalfWidth - 1.2f), 0f, 0f),
                new Vector3(0f, ArenaHalfHeight - 1.15f, 0f),
                new Vector3(0f, -(ArenaHalfHeight - 1.15f), 0f)
            };
        }

        public void BuildArena()
        {
            Transform root = new GameObject("ColosseumArena").transform;
            root.SetParent(transform, false);

            // 1. Arena sand floor & outer seating visual
            var floorObj = new GameObject("ArenaFloor");
            floorObj.transform.SetParent(root, false);
            var floorSr = floorObj.AddComponent<SpriteRenderer>();
            floorSr.sprite = ProceduralSprites.ArenaFloorSprite;
            floorSr.sortingOrder = -20;

            // 2. Smooth oval perimeter wall colliders
            BuildOvalWallColliders(root);

            // 3. Four Colosseum Iron Gates
            BuildArenaGates(root);

            // 4. Four symmetrical marble cover pillars inside the arena
            Vector2[] pillarPositions =
            {
                new Vector2(-5.4f,  3.4f),
                new Vector2( 5.4f,  3.4f),
                new Vector2(-5.4f, -3.4f),
                new Vector2( 5.4f, -3.4f)
            };

            for (int i = 0; i < pillarPositions.Length; i++)
            {
                var pObj = new GameObject($"MarblePillar_{i + 1}");
                pObj.transform.SetParent(root, false);
                pObj.transform.position = pillarPositions[i];

                var sr = pObj.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralSprites.PillarSprite;
                sr.sortingOrder = 1;

                var col = pObj.AddComponent<CircleCollider2D>();
                col.radius = 0.86f;
            }

            // 5. Flickering perimeter torch braziers
            BuildTorches(root);
        }

        private void BuildOvalWallColliders(Transform parent)
        {
            var wallGroup = new GameObject("PerimeterWalls").transform;
            wallGroup.SetParent(parent, false);

            const int segments = 40;
            for (int i = 0; i < segments; i++)
            {
                float a0 = (i / (float)segments) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                float mid = (a0 + a1) * 0.5f;

                Vector2 p0 = new Vector2(Mathf.Cos(a0) * ArenaHalfWidth, Mathf.Sin(a0) * ArenaHalfHeight);
                Vector2 p1 = new Vector2(Mathf.Cos(a1) * ArenaHalfWidth, Mathf.Sin(a1) * ArenaHalfHeight);
                Vector2 center = (p0 + p1) * 0.5f;
                Vector2 tangent = p1 - p0;
                float segLen = tangent.magnitude;
                Vector2 outward = new Vector2(Mathf.Cos(mid) / ArenaHalfWidth, Mathf.Sin(mid) / ArenaHalfHeight).normalized;

                var segObj = new GameObject($"WallSeg_{i}");
                segObj.transform.SetParent(wallGroup, false);
                segObj.transform.position = center + outward * 0.45f;
                float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
                segObj.transform.rotation = Quaternion.Euler(0f, 0f, angle);

                var box = segObj.AddComponent<BoxCollider2D>();
                box.size = new Vector2(segLen + 0.35f, 0.9f);
            }
        }

        private void BuildArenaGates(Transform parent)
        {
            var gateGroup = new GameObject("ArenaGates").transform;
            gateGroup.SetParent(parent, false);

            (Vector3 pos, float rot)[] gates =
            {
                (new Vector3(ArenaHalfWidth + 0.1f, 0f, 0f), 90f),
                (new Vector3(-(ArenaHalfWidth + 0.1f), 0f, 0f), -90f),
                (new Vector3(0f, ArenaHalfHeight + 0.1f, 0f), 180f),
                (new Vector3(0f, -(ArenaHalfHeight + 0.1f), 0f), 0f)
            };

            for (int i = 0; i < gates.Length; i++)
            {
                var gObj = new GameObject($"Gate_{i + 1}");
                gObj.transform.SetParent(gateGroup, false);
                gObj.transform.position = gates[i].pos;
                gObj.transform.rotation = Quaternion.Euler(0f, 0f, gates[i].rot);

                var sr = gObj.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralSprites.GateSprite;
                sr.sortingOrder = -4;
            }
        }

        private void BuildTorches(Transform parent)
        {
            var torchGroup = new GameObject("Torches").transform;
            torchGroup.SetParent(parent, false);

            float[] anglesDeg = { 28f, 62f, 118f, 152f, 208f, 242f, 298f, 332f };
            for (int i = 0; i < anglesDeg.Length; i++)
            {
                float rad = anglesDeg[i] * Mathf.Deg2Rad;
                Vector3 pos = new Vector3(
                    Mathf.Cos(rad) * (ArenaHalfWidth + 0.55f),
                    Mathf.Sin(rad) * (ArenaHalfHeight + 0.55f),
                    0f
                );

                var tObj = new GameObject($"Torch_{i + 1}");
                tObj.transform.SetParent(torchGroup, false);
                tObj.transform.position = pos;

                var sr = tObj.AddComponent<SpriteRenderer>();
                sr.sprite = ProceduralSprites.TorchSprite;
                sr.sortingOrder = 0;

                tObj.AddComponent<TorchFlicker>();
            }
        }
    }

    internal class TorchFlicker : MonoBehaviour
    {
        private float phase;
        private Vector3 baseScale;

        private void Start()
        {
            phase = Random.Range(0f, 100f);
            baseScale = transform.localScale;
        }

        private void Update()
        {
            float flicker = 0.94f + Mathf.PerlinNoise(Time.time * 9f, phase) * 0.18f;
            transform.localScale = baseScale * flicker;
        }
    }
}
