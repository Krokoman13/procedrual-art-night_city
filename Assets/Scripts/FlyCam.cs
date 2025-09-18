using UnityEngine;

public class FlyCam : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float fastMoveMultiplier = 3f;
    public float slowMoveMultiplier = 0.25f;

    [Header("Look Settings")]
    public float lookSensitivity = 2f;
    public float lookSmoothing = 5f;

    private Vector2 smoothedVelocity;
    private Vector2 currentLookingPos;

    void Update()
    {
        // --- Mouse look ---
        if (Input.GetMouseButton(1)) // right mouse button held
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Vector2 mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
            mouseDelta = Vector2.Scale(mouseDelta, Vector2.one * lookSensitivity);

            smoothedVelocity = Vector2.Lerp(smoothedVelocity, mouseDelta, 1f / lookSmoothing);
            currentLookingPos += smoothedVelocity;

            transform.rotation = Quaternion.AngleAxis(currentLookingPos.x, Vector3.up) * Quaternion.AngleAxis(-currentLookingPos.y, Vector3.right);
        } else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // --- Movement ---
        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift)) speed *= fastMoveMultiplier;
        if (Input.GetKey(KeyCode.LeftControl)) speed *= slowMoveMultiplier;

        Vector3 move = new Vector3(
            Input.GetAxis("Horizontal"), // A/D
            (Input.GetKey(KeyCode.E) ? 1 : 0) - (Input.GetKey(KeyCode.Q) ? 1 : 0), // Q/E for down/up
            Input.GetAxis("Vertical") // W/S
        );

        transform.Translate(move * speed * Time.deltaTime, Space.Self);
    }
}
