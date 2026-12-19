using UnityEngine;

public class Faller : MonoBehaviour
{
    public enum Kind { Hazard, Coin }
    public Kind kind;
    public int value = 1;
    [HideInInspector] public float fallSpeed = 4f;

    Transform player;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        if (kind == Kind.Coin && player != null && Upgrades.MagnetRadius > 0f)
        {
            if (Vector2.Distance(transform.position, player.position) < Upgrades.MagnetRadius)
            {
                transform.position = Vector3.MoveTowards(transform.position, player.position, 12f * Time.deltaTime);
                return;
            }
        }

        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        if (transform.position.y < -12f) Destroy(gameObject);
    }
}