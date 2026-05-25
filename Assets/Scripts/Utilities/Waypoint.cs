using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private int index = 0;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);

        Waypoint[] allWaypoints = FindObjectsOfType<Waypoint>();
        System.Array.Sort(allWaypoints, (a, b) => a.index.CompareTo(b.index));

        for (int i = 0; i < allWaypoints.Length - 1; i++)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(allWaypoints[i].transform.position, allWaypoints[i + 1].transform.position);
        }
    }

    public int GetIndex() => index;
}
