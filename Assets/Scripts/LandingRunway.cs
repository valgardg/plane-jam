using TMPro;
using UnityEngine;

public class LandingRunway : MonoBehaviour
{
    public TMP_Text distanceText;
    public GameObject plane;

    public GameObject targetRunway;

    [Header("Padding (in world units from screen edge)")]
    public float paddingTop = 0.5f;
    public float paddingBottom = 0.5f;

    [Header("Horizontal Position (0=left, 1=right, 0.5=center)")]
    [Range(0f, 1f)]
    public float viewportX = 0.1f;

    private Camera cam;
    private float minY;
    private float maxY;

    void Start()
    {
        cam = Camera.main;
        CalculateBounds();
    }

    void CalculateBounds()
    {
        // Orthographic cameras have a fixed world-space size regardless of depth
        float camHeight = cam.orthographicSize;
        float camCenterY = cam.transform.position.y;

        minY = camCenterY - camHeight + paddingBottom;
        maxY = camCenterY + camHeight - paddingTop;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateDistanceText();
        TrackRunwayPosition();   
    }

    private void TrackRunwayPosition()
    {
        CalculateBounds();

        float clampedY = Mathf.Clamp(targetRunway.transform.position.y, minY, maxY);

        // Convert a fixed viewport X to world space each frame
        // 0 = left edge, 1 = right edge, 0.1 = 10% from left etc.
        float worldX = cam.ViewportToWorldPoint(new Vector3(viewportX, 0, 0)).x;

        transform.position = new Vector3(
            worldX,
            clampedY,
            transform.position.z
        );
    }

    private void UpdateDistanceText()
    {
        if (plane == null || targetRunway == null) return;
        distanceText.text = $"Distance to runway: {Vector2.Distance(plane.transform.position, targetRunway.transform.position):0} m";
    }
}
