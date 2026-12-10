using UnityEngine;
using System.Collections.Generic;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private Color flashColor = new Color(1f, 0.8f, 0.8f);
    [SerializeField] private float strength = 2.5f;
    [SerializeField] private float duration = 0.15f;

    private readonly List<Renderer> renderers = new List<Renderer>();
    private readonly List<Color> baseColors = new List<Color>();
    private MaterialPropertyBlock block;
    private float timeLeft;
    private bool flashing;

    private void Awake()
    {
        block = new MaterialPropertyBlock();

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
            if (r.sharedMaterial == null || !r.sharedMaterial.HasProperty("_Color")) continue;

            renderers.Add(r);
            baseColors.Add(r.sharedMaterial.color);
        }
    }

    private void Start()
    {
        GetComponent<Health>().Damaged += OnDamaged;
    }

    private void OnDamaged(float amount)
    {
        timeLeft = duration;
        flashing = true;
    }

    private void Update()
    {
        if (!flashing) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            foreach (Renderer r in renderers)
                r.SetPropertyBlock(null);

            flashing = false;
            return;
        }

        float k = timeLeft / duration;
        Color boost = Color.Lerp(Color.white, flashColor * strength, k);

        for (int i = 0; i < renderers.Count; i++)
        {
            Color c = baseColors[i] * boost;
            c.a = baseColors[i].a;

            renderers[i].GetPropertyBlock(block);
            block.SetColor("_Color", c);
            renderers[i].SetPropertyBlock(block);
        }
    }
    public void Clear()
    {
        foreach (Renderer r in renderers)
            r.SetPropertyBlock(null);

        flashing = false;
    }
}
