using UnityEngine;

public class SpellTrack : MonoBehaviour
{
    public LineRenderer lineRenderer; // Assign this in the Inspector
    public int numSegments = 5; // Number of segments in the track
    public float segmentLength = 1f; // Length of each segment

    private Vector3[] points;

    void Start()
    {
        GenerateLine();
    }

    // Generates a line with the specified number of segments
    void GenerateLine()
    {
        points = new Vector3[numSegments + 1];

        Vector3 currentPosition = transform.position; // Starting position
        for (int i = 0; i <= numSegments; i++)
        {
            points[i] = currentPosition;
            currentPosition += new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0).normalized * segmentLength;
        }

        lineRenderer.positionCount = points.Length;
        lineRenderer.SetPositions(points);
    }

    // Expose points for the circle to use
    public Vector3[] GetPoints()
    {
        return points;
    }
}
