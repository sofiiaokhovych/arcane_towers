using UnityEngine;

public class SpellEffect : MonoBehaviour
{
    [SerializeField] private Renderer circle;
    [SerializeField] private ParticleSystem[] areaParticles;
    [SerializeField] private float lifetime = 0.9f;

    private MaterialPropertyBlock block;
    private float radius;
    private float age;

    public void Play(float spellRadius)
    {
        radius = spellRadius;
        block = new MaterialPropertyBlock();

        float diameter = radius * 2f + 1f;
        circle.transform.localScale = new Vector3(diameter, diameter, 1f);

        foreach (ParticleSystem ps in areaParticles)
        {
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.radius = radius * 0.9f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTimeMultiplier *= (radius * radius) / 9f;

            ps.Play();
        }
    }

    private void Update()
    {
        age += Time.deltaTime;
        float t = age / lifetime;

        float fade = t < 0.2f ? t / 0.2f : 1f - (t - 0.2f) / 0.8f;
        fade = Mathf.Clamp01(fade);

        float grow = Mathf.SmoothStep(0.6f, 1f, Mathf.Clamp01(t * 3f));

        circle.GetPropertyBlock(block);
        block.SetFloat("_Radius", radius * grow);
        block.SetFloat("_Fade", fade);
        circle.SetPropertyBlock(block);

        if (age >= lifetime + 0.3f)
            Destroy(gameObject);
    }
}