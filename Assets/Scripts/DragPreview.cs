using UnityEngine;
using System.Collections.Generic;

public class DragPreview : MonoBehaviour
{
    [SerializeField] private GameObject unitGhost;
    [SerializeField] private GameObject spellFill;
    [SerializeField] private LineRenderer spellRim;
    [SerializeField] private Material okMaterial;
    [SerializeField] private Material badMaterial;
    [SerializeField] private int rimSegments = 64;
    [SerializeField] private Faction faction = Faction.Undead;

    private readonly Dictionary<UnitData, GameObject> ghosts = new Dictionary<UnitData, GameObject>();
    private GameObject activeGhost;
    private bool lastValid;

    private float surfaceY;

    private void Start()
    {
        if (Physics.Raycast(new Vector3(0f, 10f, -6f), Vector3.down, out RaycastHit hit, 20f))
        {
            surfaceY = hit.point.y;
        }
        spellRim.loop = true;
        spellRim.useWorldSpace = true;
        spellRim.positionCount = rimSegments;
        spellRim.widthMultiplier = 0.1f;

        Hide();
    }

    public void Hide()
    {
        if (activeGhost != null)
        {
            activeGhost.SetActive(false);
            activeGhost = null;
        }
        unitGhost.SetActive(false);
        spellFill.SetActive(false);
        spellRim.gameObject.SetActive(false);
    }

    public void Show(CardData card, Vector3 point, bool valid)
    {
        if (card is SpellData spell)
        {
            if (activeGhost != null)
            {
                activeGhost.SetActive(false);
                activeGhost = null;
            }
            unitGhost.SetActive(false);
            spellFill.SetActive(true);
            spellRim.gameObject.SetActive(true);

            float radius = spell.radius;

            spellFill.transform.position = new Vector3(point.x, surfaceY + 0.04f, point.z);
            spellFill.transform.localScale = new Vector3(radius * 2f, 0.01f, radius * 2f);

            for (int i = 0; i < rimSegments; i++)
            {
                float angle = i * Mathf.PI * 2f / rimSegments;
                float x = point.x + Mathf.Cos(angle) * radius;
                float z = point.z + Mathf.Sin(angle) * radius;

                spellRim.SetPosition(i, new Vector3(x, surfaceY + 0.06f, z));
            }
        }
        else if (card is UnitData unit)
        {
            spellFill.SetActive(false);
            spellRim.gameObject.SetActive(false);

            GameObject ghost = GetGhost(unit);

            if (activeGhost != ghost)
            {
                if (activeGhost != null) activeGhost.SetActive(false);

                activeGhost = ghost;
                ghost.SetActive(true);
                ApplyMaterial(ghost, valid ? okMaterial : badMaterial);
                lastValid = valid;
            }
            else if (valid != lastValid)
            {
                ApplyMaterial(ghost, valid ? okMaterial : badMaterial);
                lastValid = valid;
            }

            ghost.transform.position = new Vector3(point.x, surfaceY + 0.5f, point.z);
        }
    }

    private GameObject GetGhost(UnitData unit)
    {
        if (ghosts.TryGetValue(unit, out GameObject existing))
            return existing;

        GameObject prefab = unit.GetPrefab(faction);
        Transform visual = prefab != null ? prefab.transform.Find("Visual") : null;

        GameObject holder = new GameObject(unit.displayName + " Ghost");
        holder.transform.SetParent(transform);

        if (visual != null)
        {
            GameObject model = Instantiate(visual.gameObject, holder.transform);

            foreach (AttackEvents e in model.GetComponentsInChildren<AttackEvents>())
                Destroy(e);

            foreach (Renderer r in model.GetComponentsInChildren<Renderer>())
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        holder.SetActive(false);
        ghosts[unit] = holder;
        return holder;
    }
    private void ApplyMaterial(GameObject ghost, Material material)
    {
        foreach (Renderer r in ghost.GetComponentsInChildren<Renderer>())
        {
            Material[] mats = new Material[r.sharedMaterials.Length];

            for (int i = 0; i < mats.Length; i++)
                mats[i] = material;

            r.sharedMaterials = mats;
        }
    }
}
