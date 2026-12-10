using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Tower), typeof(Health))]
public class TowerEffects : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject destructionPrefab;
    [SerializeField] private GameObject ruinsPrefab;
    [SerializeField] private float punch = 0.06f;
    [SerializeField] private float punchTime = 0.15f;
    [SerializeField] private float sinkDepth = 4f;
    [SerializeField] private float sinkTime = 2f;
    [SerializeField] private float shakeAmount = 0.06f;

    [SerializeField] private float particleScaleX = 1f;
    [SerializeField] private float particleScaleZ = 1f;

    private Vector3 baseScale;
    private float punchLeft;
    private bool sinking;

    private void Start()
    {
        baseScale = visual.localScale;

        GetComponent<Tower>().Shot += OnShot;

        Health health = GetComponent<Health>();
        health.DestroyOnDeath = false;
        health.Died += OnDied;
    }

    private void OnShot()
    {
        punchLeft = punchTime;

        if (muzzleFlash != null)
            muzzleFlash.Play();
    }

    private void Update()
    {
        if (sinking) return;

        if (punchLeft > 0f)
        {
            punchLeft -= Time.deltaTime;
            float k = Mathf.Sin(Mathf.Clamp01(punchLeft / punchTime) * Mathf.PI);
            visual.localScale = baseScale * (1f + punch * k);
        }
        else
        {
            visual.localScale = baseScale;
        }
    }
    private void OnDied(Health h)
    {
        AudioManager.Play(AudioManager.Instance?.towerDestroyed, 0.95f);
        sinking = true;
        visual.localScale = baseScale;

        HitFlash hitFlash = GetComponent<HitFlash>();

        if (hitFlash != null)
            hitFlash.Clear();

        bool isMainFortress = GetComponent<Tower>().IsMainFortress;

        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        NavMeshObstacle obstacle = GetComponent<NavMeshObstacle>();
        if (obstacle != null) obstacle.enabled = false;

        foreach (Canvas canvas in GetComponentsInChildren<Canvas>())
            canvas.gameObject.SetActive(false);

        if (destructionPrefab != null)
        {
            GameObject particles = Instantiate(
                destructionPrefab,
                transform.position,
                Quaternion.identity,
                transform
            );

            particles.transform.localScale =
                new Vector3(particleScaleX, 0.2f, particleScaleZ);

            if (isMainFortress)
            {
                foreach (ParticleSystem ps in particles.GetComponentsInChildren<ParticleSystem>())
                {
                    var main = ps.main;
                    main.useUnscaledTime = true;
                }
            }
        }

        if (ruinsPrefab != null)
            Instantiate(ruinsPrefab, transform.position, transform.rotation);

        StartCoroutine(Sink(isMainFortress));
    }
    private IEnumerator Sink(bool useUnscaledTime)
    {
        Vector3 start = visual.localPosition;
        float elapsed = 0f;

        while (elapsed < sinkTime)
        {
            elapsed += useUnscaledTime
                ? Time.unscaledDeltaTime
                : Time.deltaTime;

            float k = Mathf.Clamp01(elapsed / sinkTime);

            // Плавний початок і кінець руху
            float eased = Mathf.SmoothStep(0f, 1f, k);

            Vector3 shake = new Vector3(
                Random.Range(-1f, 1f),
                0f,
                Random.Range(-1f, 1f)
            ) * shakeAmount * (1f - k);

            visual.localPosition =
                start + Vector3.down * sinkDepth * eased + shake;

            yield return null;
        }

        Destroy(gameObject);
    }
}