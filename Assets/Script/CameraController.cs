using UnityEngine;

// Endless runner camera.
// Put this on the Main Camera and drag the Player into the "Player" box.
// The camera stays behind the player, moves forward with them,
// and slides smoothly left/right when they change lane.
public class CameraController : MonoBehaviour
{
    public Transform player;            // the object the camera follows (drag the Player here)
    public float distanceBehind = 7f;   // how far behind the player the camera sits
    public float height = 3.5f;         // how high above the player the camera sits
    public float sideOffset = 0f;       // move the camera left (-) or right (+) of the player
    public float sideSmoothness = 5f;   // how quickly the camera slides to a new lane (bigger = faster)
    public bool followJumps = false;    // tick this if you want the camera to go up and down when the player jumps

    float cameraY;

    void Start()
    {
        // Remember the height the camera should stay at
        cameraY = player.position.y + height;
    }

    // LateUpdate runs AFTER the player has moved this frame,
    // so the camera always uses the player's newest position (no shaking)
    void LateUpdate()
    {
        Vector3 newPosition = transform.position;

        // Left / right: slide smoothly towards the player's lane
        float targetX = player.position.x + sideOffset;
        newPosition.x = Mathf.Lerp(newPosition.x, targetX, sideSmoothness * Time.deltaTime);

        // Up / down: stay at the same height, unless followJumps is ticked
        if (followJumps)
        {
            newPosition.y = player.position.y + height;
        }
        else
        {
            newPosition.y = cameraY;
        }

        // Forward: always stay the same distance behind the player
        newPosition.z = player.position.z - distanceBehind;

        transform.position = newPosition;
    }
}
