using System.Collections.Generic;
using UnityEngine;

public class Path : NewMonoBehaviour
{
    [SerializeField] private List<Transform> waypoints = new();
    public Transform GetPoint(int index)
    {
        if (index < 0 || index >= waypoints.Count) return null;
        return waypoints[index];
    }

    public int Length => waypoints.Count;//
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Count == 0) return;

        Gizmos.color = Color.green;

        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null) continue;



            Gizmos.DrawSphere(waypoints[i].position, 0.2f);
            if (i < waypoints.Count - 1 && waypoints[i + 1] != null)
            {
                Gizmos.DrawLine(
                    waypoints[i].position,
                    waypoints[i + 1].position
                );
            }
        }
    }
}
