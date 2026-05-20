using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AltitudeRuler : MonoBehaviour
{
    public Transform plane;

    public RectTransform tickContainer;
    public GameObject tickPrefab;

    public int tickCount = 20;

    public float altitudeSpacing = 10f;
    public float pixelsPerUnit = 20f;

    private List<RectTransform> ticks =
        new List<RectTransform>();

    void Start()
    {
        for (int i = 0; i < tickCount; i++)
        {
            GameObject tick =
                Instantiate(
                    tickPrefab,
                    tickContainer);

            ticks.Add(
                tick.GetComponent<RectTransform>());
        }
    }

    void Update()
    {
        float altitude = plane.position.y;

        int centerAltitude =
            Mathf.RoundToInt(altitude);

        for (int i = 0; i < ticks.Count; i++)
        {
            int offset =
                i - tickCount / 2;

            float tickAltitude =
                centerAltitude +
                offset * altitudeSpacing;

            float y =
                (tickAltitude - altitude)
                * pixelsPerUnit;

            ticks[i].anchoredPosition =
                new Vector2(0, y);

            TMP_Text label =
                ticks[i]
                .GetComponentInChildren<TMP_Text>();

            label.text =
                tickAltitude.ToString("0");
        }
    }
}