using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] private Lane[] lanes;

    [SerializeField] private UnitData testUnit;
    [SerializeField] private Transform testPoint;

    [SerializeField] private Faction faction;

    private Lane FindNearestLane(Vector3 point)
    {
        Lane best = null;
        float bestDistance = float.MaxValue;

        foreach (Lane lane in lanes)
        {
            float d = lane.DistanceTo(point);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = lane;
            }
        }

        return best;
    }

    public void Spawn(UnitData data, Vector3 point)
    {
        Lane lane = FindNearestLane(point);
        Vector3 position = new Vector3(point.x, 0.5f, point.z);

        GameObject obj = Instantiate(data.GetPrefab(faction), position, Quaternion.identity);

        obj.GetComponent<Unit>().Initialize(data, team);
        obj.GetComponent<UnitMovement>().SetPath(lane.GetPath());

        // One shared tabletop placement sound for all units.
        AudioManager.Play(AudioManager.Instance?.unitSpawn, 0.4f);
    }

    [ContextMenu("Test Spawn")]
    private void TestSpawn()
    {
        Spawn(testUnit, testPoint.position);
    }
}