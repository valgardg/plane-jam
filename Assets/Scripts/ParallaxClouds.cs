using UnityEngine;

public class ParallaxClouds : MonoBehaviour
{
    [System.Serializable]
    public class CloudLayer
    {
        public float speed = 1f;
        public float yPosition = 3f;
        public float yVariance = 30f;
        public float scale = 1f;
        public float alpha = 0.85f;
        public int cloudCount = 5;
    }

    [Header("Setup")]
    public Sprite cloudSprite;
    public float spawnX = 20f;       // how far right to spawn off-screen
    public float despawnX = -20f;    // how far left before recycling

    [Header("Layers")]
    public CloudLayer[] layers = new CloudLayer[]
    {
        new CloudLayer { speed = 0.8f, yPosition = 2f,  scale = 0.5f, alpha = 0.35f, cloudCount = 4 },
        new CloudLayer { speed = 1.8f, yPosition = 0f,  scale = 0.8f, alpha = 0.55f, cloudCount = 4 },
        new CloudLayer { speed = 3.2f, yPosition = -1f, scale = 1.2f, alpha = 0.85f, cloudCount = 3 },
    };

    void Start()
    {
        foreach (var layer in layers)
            SpawnLayer(layer);
    }

    void SpawnLayer(CloudLayer layer)
    {
        for (int i = 0; i < layer.cloudCount; i++)
        {
            // spread initial clouds evenly across the screen width
            float startX = Mathf.Lerp(despawnX, spawnX, (float)i / layer.cloudCount);
            SpawnCloud(layer, startX);
        }
    }

    void SpawnCloud(CloudLayer layer, float x)
    {
        var go = new GameObject("Cloud");
        go.transform.parent = this.transform;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = cloudSprite;
        sr.color = new Color(1f, 1f, 1f, layer.alpha);
        sr.sortingOrder = Mathf.RoundToInt(layer.speed); // faster = closer = drawn on top

        float y = layer.yPosition + Random.Range(-layer.yVariance, layer.yVariance);
        float s = layer.scale * Random.Range(0.8f, 1.2f);
        go.transform.position = new Vector3(x, y, 0f);
        go.transform.localScale = Vector3.one * s;

        go.AddComponent<CloudMover>().Init(layer.speed, spawnX, despawnX);
    }
}