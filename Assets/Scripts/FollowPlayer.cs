using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    public float xOffset = 5f; // Distance to keep from the player
    public float yOffset = 2f; // Distance to keep from the player vertically

    void Update()
    {
        if (player != null)
        {
            Vector3 newPosition = player.transform.position;
            newPosition.z = transform.position.z; // Keep the camera's z position unchanged
            newPosition.x += xOffset;
            newPosition.y += yOffset;
            transform.position = newPosition;
        }
    }
}
