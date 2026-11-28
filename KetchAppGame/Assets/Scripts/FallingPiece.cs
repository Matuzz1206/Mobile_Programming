using UnityEngine;

public class FallingPiece : MonoBehaviour
{
    float velocity;

    void Update()
    {
        velocity += 20f * Time.deltaTime;
        transform.position += Vector3.down * velocity * Time.deltaTime;

        if (transform.position.y < Camera.main.transform.position.y - 15f)
            Destroy(gameObject);
    }
}