using TMPro;
using UnityEngine;

public class PlaneStatsUI : MonoBehaviour
{
    public PlaneController planeController;
    public GameObject plane;

    public TMP_Text throttleText;
    public TMP_Text velocityText;
    public TMP_Text altitudeText;

    public TMP_Text landingAngle;

    void Update()
    {
        if (planeController == null || plane == null) return;
        throttleText.text = $"Throttle: {planeController.Throttle * 100f:0}%";
        velocityText.text = $"Velocity: {Vector2.Dot(planeController.Velocity, planeController.transform.right):0} m/s";
        altitudeText.text = $"Altitude: {plane.transform.position.y:0} m";

        float angle = Vector2.Angle(planeController.transform.right, Vector2.right);

        landingAngle.text = $"Landing Angle: {angle:0}°";
    }
}
