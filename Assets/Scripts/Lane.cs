using UnityEngine;

public class Lane : MonoBehaviour
{
    public Transform[] GetPath()
    {
        Transform[] points = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            points[i] = transform.GetChild(i);
        }

        return points;
    }

    public float DistanceTo(Vector3 point)
    {
        float best = float.MaxValue;

        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 p = transform.GetChild(i).position;
            p.y = point.y;

            float d = Vector3.Distance(point, p);
            if (d < best) best = d;
        }

        return best;
    }
}
