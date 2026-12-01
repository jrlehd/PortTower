using System.Collections.Generic;
using UnityEngine;

//웨이포인트 경로
public class WaypointPath : MonoBehaviour
{
    public List<Transform> waypoints = new List<Transform>();

    void Awake()
    {
        InitWaypoints();
    }

    //웨이포인트 초기화
    void InitWaypoints()
    {
        if (waypoints.Count == 0)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                waypoints.Add(transform.GetChild(i));
            }
        }
    }

    //에디터 경로 시각화
    void OnDrawGizmos()
    {
        if (transform.childCount < 2)
        {
            return;
        }

        Gizmos.color = Color.green;
        for (int i = 0; i < transform.childCount - 1; i++)
        {
            if (transform.GetChild(i) != null && transform.GetChild(i + 1) != null)
            {
                Gizmos.DrawLine(transform.GetChild(i).position, transform.GetChild(i + 1).position);
            }
        }
    }
}
