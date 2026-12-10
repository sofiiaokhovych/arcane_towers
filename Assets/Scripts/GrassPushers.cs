using UnityEngine;

public class GrassPushers : MonoBehaviour
{
    private readonly Vector4[] pushers = new Vector4[32];

    private void Update()
    {
        Unit[] units = FindObjectsByType<Unit>(FindObjectsSortMode.None);
        int count = 0;

        foreach (Unit u in units)
        {
            if (count >= 32) break;
            if (u.Data != null && u.Data.isFlying) continue;

            Vector3 p = u.transform.position;
            pushers[count] = new Vector4(p.x, p.y, p.z, 0f);
            count++;
        }

        Shader.SetGlobalVectorArray("_Pushers", pushers);
        Shader.SetGlobalFloat("_PusherCount", count);
    }
}