using UnityEngine;

public class CloudMover : MonoBehaviour
{
    float speed; // 0 = locked to camera, 1 = fully in world space
    float spawnX, despawnX;
    Transform cam;
    float lastCamX;

    public void Init(float speed, float spawnX, float despawnX)
    {
        this.speed = speed;
        this.spawnX = spawnX;
        this.despawnX = despawnX;
        cam = Camera.main.transform;
        lastCamX = cam.position.x;
    }

    void Update()
    {
        float camDeltaX = cam.position.x - lastCamX;
        lastCamX = cam.position.x;

        // only apply parallax on X, leave Y alone
        transform.position += new Vector3(-camDeltaX * speed, 0f, 0f);

        // recycle X relative to camera, but keep world Y
        if (transform.position.x < cam.position.x + despawnX)
        {
            float x = cam.position.x + spawnX + Random.Range(0f, 5f);
            transform.position = new Vector3(x, transform.position.y, 0f);
        }
    }
}