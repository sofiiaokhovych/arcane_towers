using UnityEngine;
using System.Collections.Generic;

public class TileGrass : MonoBehaviour
{
    [SerializeField] private Material material;
    [SerializeField] private Color[] grassColors;
    [SerializeField] private float colorTolerance = 0.08f;
    [SerializeField] private float density = 40f;
    [SerializeField] private float bladeWidth = 0.25f;
    [SerializeField] private float bladeHeight = 0.45f;
    [SerializeField] private float baseDarken = 0.55f;
    [SerializeField] private float tipLighten = 0.2f;
    [SerializeField] private Transform[] avoid;
    [SerializeField] private float avoidRadius = 1.6f;
    [SerializeField] private int seed = 1;

    private class Group
    {
        public Color color;
        public List<Matrix4x4> matrices = new List<Matrix4x4>();
    }

    private struct DrawBatch
    {
        public Matrix4x4[] matrices;
        public MaterialPropertyBlock block;
    }

    private struct FaceTri
    {
        public Vector3 a, b, c;
        public Color color;
    }

    private Mesh bladeMesh;
    private bool warned;
    private readonly List<DrawBatch> batches = new List<DrawBatch>();
    private readonly Dictionary<Mesh, List<FaceTri>> faceCache = new Dictionary<Mesh, List<FaceTri>>();

    private void Start()
    {
        material.enableInstancing = true;
        bladeMesh = BuildBladeMesh();
        CollectBlades();
    }

    private void Update()
    {
        foreach (DrawBatch b in batches)
            Graphics.DrawMeshInstanced(bladeMesh, 0, material, b.matrices, b.matrices.Length, b.block);
    }
    private Mesh BuildBladeMesh()
    {
        float w = bladeWidth / 2f;
        float h = bladeHeight;

        Mesh m = new Mesh();
        m.vertices = new Vector3[]
        {
            new Vector3(-w, 0, 0), new Vector3(w, 0, 0), new Vector3(w, h, 0), new Vector3(-w, h, 0),
            new Vector3(0, 0, -w), new Vector3(0, 0, w), new Vector3(0, h, w), new Vector3(0, h, -w)
        };
        m.uv = new Vector2[]
        {
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1)
        };
        m.triangles = new int[] { 0, 2, 1, 0, 3, 2, 4, 6, 5, 4, 7, 6 };
        m.RecalculateBounds();
        return m;
    }
    private bool IsGrassColor(Color color)
    {
        foreach (Color g in grassColors)
        {
            float d = Mathf.Abs(color.r - g.r) + Mathf.Abs(color.g - g.g) + Mathf.Abs(color.b - g.b);
            if (d <= colorTolerance * 3f) return true;
        }

        return false;
    }
    private List<FaceTri> GetFaces(Mesh m, Texture2D tex)
    {
        if (faceCache.TryGetValue(m, out List<FaceTri> cached)) return cached;

        List<FaceTri> result = new List<FaceTri>();
        Vector3[] v = m.vertices;
        Vector3[] n = m.normals;
        Vector2[] uv = m.uv;
        int[] t = m.triangles;

        for (int i = 0; i < t.Length; i += 3)
        {
            Vector3 normal = n[t[i]] + n[t[i + 1]] + n[t[i + 2]];
            if (normal.normalized.y < 0.9f) continue;

            Vector2 center = (uv[t[i]] + uv[t[i + 1]] + uv[t[i + 2]]) / 3f;
            int px = Mathf.Clamp(Mathf.FloorToInt(center.x * tex.width), 0, tex.width - 1);
            int py = Mathf.Clamp(Mathf.FloorToInt(center.y * tex.height), 0, tex.height - 1);
            Color color = tex.GetPixel(px, py);

            if (!IsGrassColor(color)) continue;

            result.Add(new FaceTri { a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]], color = color });
        }

        faceCache[m] = result;
        return result;
    }
    private void Scatter(Vector3 a, Vector3 b, Vector3 c, Color color, System.Random rng, Dictionary<int, Group> groups)
    {
        float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
        float exact = area * density;
        int count = (int)exact;
        if (rng.NextDouble() < exact - count) count++;

        if (count == 0) return;

        Color32 key32 = color;
        int key = (key32.r << 16) | (key32.g << 8) | key32.b;

        if (!groups.TryGetValue(key, out Group group))
        {
            group = new Group { color = color };
            groups[key] = group;
        }

        for (int i = 0; i < count; i++)
        {
            float r1 = Mathf.Sqrt((float)rng.NextDouble());
            float r2 = (float)rng.NextDouble();
            Vector3 p = (1f - r1) * a + r1 * (1f - r2) * b + r1 * r2 * c;

            if (IsAvoided(p)) continue;

            float s = 0.8f + (float)rng.NextDouble() * 0.4f;
            float tall = 0.7f + (float)rng.NextDouble() * 0.9f;
            Quaternion rot = Quaternion.Euler(0f, (float)rng.NextDouble() * 90f, 0f);

            group.matrices.Add(Matrix4x4.TRS(p, rot, new Vector3(s, tall, s)));
        }
    }

    private bool IsAvoided(Vector3 p)
    {
        foreach (Transform t in avoid)
        {
            if (t != null && new Vector2(p.x - t.position.x, p.z - t.position.z).magnitude < avoidRadius)
                return true;
        }

        return false;
    }
    private void CollectBlades()
    {
        System.Random rng = new System.Random(seed);
        Dictionary<int, Group> groups = new Dictionary<int, Group>();

        foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>())
        {
            Renderer r = mf.GetComponent<Renderer>();
            Texture2D tex = r != null && r.sharedMaterial != null ? r.sharedMaterial.mainTexture as Texture2D : null;

            if (mf.sharedMesh == null || tex == null) continue;

            if (!mf.sharedMesh.isReadable || !tex.isReadable)
            {
                if (!warned)
                    Debug.LogWarning("TileGrass: увімкніть Read/Write у моделі тайла й у текстурі палітри");

                warned = true;
                continue;
            }

            Matrix4x4 toWorld = mf.transform.localToWorldMatrix;

            foreach (FaceTri f in GetFaces(mf.sharedMesh, tex))
            {
                Scatter(toWorld.MultiplyPoint3x4(f.a), toWorld.MultiplyPoint3x4(f.b),
                        toWorld.MultiplyPoint3x4(f.c), f.color, rng, groups);
            }
        }
        int total = 0;

        foreach (Group g in groups.Values)
            total += g.matrices.Count;

        Debug.Log("TileGrass: стебел " + total);
        MakeBatches(groups);
    }
    
    private void MakeBatches(Dictionary<int, Group> groups)
    {
        foreach (Group g in groups.Values)
        {
            Color dark = g.color * baseDarken;
            dark.a = 1f;

            MaterialPropertyBlock block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", dark);
            block.SetColor("_TipColor", Color.Lerp(g.color, Color.white, tipLighten));

            for (int start = 0; start < g.matrices.Count; start += 1000)
            {
                int length = Mathf.Min(1000, g.matrices.Count - start);
                batches.Add(new DrawBatch { matrices = g.matrices.GetRange(start, length).ToArray(), block = block });
            }
        }
    }
}