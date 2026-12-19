using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 12f;
    public float limitX = 4.5f;

    Camera cam;

    void Start() { cam = Camera.main; }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;

        if (Input.GetMouseButton(0)) 
        {
            float targetX = cam.ScreenToWorldPoint(Input.mousePosition).x;
            targetX = Mathf.Clamp(targetX, -limitX, limitX);

            float speed = moveSpeed + Upgrades.SpeedBonus;
            float newX = Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime);
            transform.position = new Vector3(newX, transform.position.y, 0f);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Hit: " + other.name); 

        Faller f = other.GetComponent<Faller>();
        if (f == null) return;

        if (f.kind == Faller.Kind.Coin) GameManager.Instance.AddCoins(f.value);
        else GameManager.Instance.HitPlayer();

        Destroy(other.gameObject);
    }
}