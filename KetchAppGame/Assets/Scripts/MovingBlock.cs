using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    [SerializeField] float speed = 4f;

    void Update()
    {
        float halfScreen = Camera.main.orthographicSize * Camera.main.aspect;
        float halfBlock = transform.localScale.x / 2f;
        float range = halfScreen - halfBlock;

        float x = Mathf.PingPong(Time.time * speed, range * 2f) - range;
        transform.position = new Vector3(x, transform.position.y, 0f);
    }
}   