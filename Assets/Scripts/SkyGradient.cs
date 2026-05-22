using UnityEngine;

public class SkyGradient : MonoBehaviour
{
    [Header("Altitude Range")]
    public float minAltitude = 0f;
    public float maxAltitude = 500f;

    [Header("Sky Colors")]
    public Color lowAltitudeColor  = new Color(0.53f, 0.81f, 0.92f); // light sky blue
    public Color midAltitudeColor  = new Color(0.35f, 0.63f, 0.82f); // deeper blue
    public Color highAltitudeColor = new Color(0.04f, 0.08f, 0.24f); // near-space navy

    private Camera cam;
    private Transform player;

    void Start()
    {
        cam = Camera.main;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;
        float t = Mathf.InverseLerp(minAltitude, maxAltitude, player.position.y);
        cam.backgroundColor = EvaluateSkyColor(t);
    }

    Color EvaluateSkyColor(float t)
    {
        if (t < 0.5f)
            return Color.Lerp(lowAltitudeColor, midAltitudeColor, t * 2f);
        else
            return Color.Lerp(midAltitudeColor, highAltitudeColor, (t - 0.5f) * 2f);
    }
}