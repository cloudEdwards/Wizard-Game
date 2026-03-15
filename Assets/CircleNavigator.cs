using UnityEngine;

public class CircleNavigator : MonoBehaviour
{
    public GameObject spellBook;
    private Vector3 spellTarget;
    public SpellTrack spellTrack; // Assign the track in the Inspector
    public float speed = 5f; // Speed of movement
    public GameObject circle; // Circle object that navigates the line

    private Vector3[] points; // Track points
    private int currentSegment = 0; // Current segment of the line
    private bool isNavigating = false; // Whether the circle is moving
    private Vector3 targetPoint; // Current target position for the circle

    void Start()
    {
        points = spellTrack.GetPoints();
        circle.transform.position = points[0];
        targetPoint = points[1];
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Start navigating
        {
            
            spellTarget = new Vector3(Input.mousePosition.x, Input.mousePosition.x, 0f);
            isNavigating = true;

            CastSpell();
        }

        if (isNavigating)
        {
            // NavigateCircle();
        }
    }

    void NavigateCircle()
    {
        // Move the circle towards the target point
        circle.transform.position = Vector3.MoveTowards(circle.transform.position, targetPoint, speed * Time.deltaTime);

        // Check if the circle has reached the target point
        if (Vector3.Distance(circle.transform.position, targetPoint) < 0.1f)
        {
            currentSegment++;
            if (currentSegment >= points.Length - 1)
            {
                CastSpell(); // Reached the end of the track
                return;
            }

            // Update the target point to the next segment
            targetPoint = points[currentSegment + 1];
        }
    }

    void CastSpell()
    {
        isNavigating = false;
        Debug.Log("Spell Cast!");
        // Implement fireball casting logic here

        spellBook.GetComponent<Fireball>().Cast(spellTarget);
    }
}
