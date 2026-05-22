using UnityEngine;
using System.Collections.Generic;

public class CloudSpawner : MonoBehaviour
{
    public GameObject cloudPrefab;

    [Header("Sector Settings")]
    public float radius = 25f;

    [Range(0f, 360f)]
    public float angle = 90f;

    [Header("Cloud Settings")]
    public int minimumAltitude = 50;
    public int maximumAltitude = 450;
    public int maxClouds = 10;
    public float despawnDistance = 50f;
    public float spawnInterval = 2f;
    public Transform player;

    [Header("Visualization")]
    public int arcSegments = 30;
    public Color gizmoColor = Color.cyan;

    private List<GameObject> _activeClouds = new List<GameObject>();
    private float _spawnTimer = 0.05f;

    void Update()
    {
        _spawnTimer += Time.deltaTime;
        if (player == null) return;
        if (player.transform.position.y < minimumAltitude || player.transform.position.y > maximumAltitude) return;
        if (_spawnTimer >= spawnInterval && _activeClouds.Count < maxClouds)
        {
            SpawnCloud();
            _spawnTimer = 0f;
        }

        CullDistantClouds();
    }

    private void SpawnCloud()
    {
        Vector2 spawnPosition = GetRandomPointOnArc();
        GameObject cloud = Instantiate(cloudPrefab, spawnPosition, Quaternion.identity);
        _activeClouds.Add(cloud);
        Debug.Log($"Spawn cloud at: {spawnPosition}. Active clouds: {_activeClouds.Count}");
    }

    private void CullDistantClouds()
    {
        if (player == null) return;

        for (int i = _activeClouds.Count - 1; i >= 0; i--)
        {
            // Guard against clouds that may have been destroyed externally
            if (_activeClouds[i] == null)
            {
                _activeClouds.RemoveAt(i);
                continue;
            }

            float distance = Vector2.Distance(player.position, _activeClouds[i].transform.position);

            if (distance > despawnDistance)
            {
                Debug.Log($"Despawning cloud at distance: {distance:F1}");
                Destroy(_activeClouds[i]);
                _activeClouds.RemoveAt(i);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;

        Vector2 origin = transform.position;
        Vector2 forward = transform.right;

        Vector2 leftBoundary = Rotate(forward, -angle * 0.5f);
        Vector2 rightBoundary = Rotate(forward, angle * 0.5f);

        Gizmos.DrawLine(origin, origin + leftBoundary * radius);
        Gizmos.DrawLine(origin, origin + rightBoundary * radius);

        Vector2 previousPoint = origin + leftBoundary * radius;

        for (int i = 1; i <= arcSegments; i++)
        {
            float t = i / (float)arcSegments;
            float currentAngle = Mathf.Lerp(-angle * 0.5f, angle * 0.5f, t);
            Vector2 direction = Rotate(forward, currentAngle);
            Vector2 nextPoint = origin + direction * radius;
            Gizmos.DrawLine(previousPoint, nextPoint);
            previousPoint = nextPoint;
        }

        // Visualize despawn radius around player
        if (player != null)
        {
            Gizmos.color = Color.red;
            DrawCircleGizmo(player.position, despawnDistance);
        }
    }

    private void DrawCircleGizmo(Vector3 center, float r)
    {
        int segments = 36;
        Vector3 prev = center + new Vector3(r, 0, 0);

        for (int i = 1; i <= segments; i++)
        {
            float rad = i / (float)segments * Mathf.PI * 2f;
            Vector3 next = center + new Vector3(Mathf.Cos(rad) * r, Mathf.Sin(rad) * r, 0);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }

    private Vector2 Rotate(Vector2 vector, float degrees)
    {
        float radians = degrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);
        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        );
    }

    public Vector2 GetRandomPointOnArc()
    {
        Vector2 forward = transform.right;
        float randomAngle = Random.Range(-angle * 0.5f, angle * 0.5f);
        Vector2 direction = Rotate(forward, randomAngle);
        return (Vector2)transform.position + direction * radius;
    }
}