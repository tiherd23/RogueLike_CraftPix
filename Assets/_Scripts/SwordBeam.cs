using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SwordBeam : MonoBehaviour
{
    [Header("Chỉ số Kiếm Khí")]
    public float speed = 12f;
    public float damage = 15f;
    public float lifetime = 2f;

    [Header("Cấu hình Va chạm")]
    public LayerMask whatIsEnemy;    // Trong Inspector chọn Layer "Enemy"
    public LayerMask whatIsObstacle; // Trong Inspector chọn Layer "Obstacles"

    [Header("Hình ảnh")]
    [Tooltip("Chỉnh góc bù nếu sprite bị quay dọc (thường là 0, 90, hoặc -90)")]
    public float rotationOffset = 0f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Tự hủy để tránh rác bộ nhớ sau một khoảng thời gian
        Destroy(gameObject, lifetime);
    }

    /// <summary>
    /// Thiết lập hướng bay và góc xoay. Gọi từ script Player ngay khi Instantiate.
    /// </summary>
    public void Setup(Vector2 direction)
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        // 1. Bay theo hướng (Dùng linearVelocity cho Unity 6)
        rb.linearVelocity = direction.normalized * speed;

        // 2. Xoay Sprite theo hướng bay
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotationOffset);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        int collisionLayer = 1 << collision.gameObject.layer;

        // 1. Chạm vào Quái (Enemy)
        if ((collisionLayer & whatIsEnemy) != 0)
        {
            // Lấy script máu trên người quái (Đảm bảo script trên quái tên là EnemyHealth)
            EnemyHealth enemy = collision.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log($"<color=cyan>Kiếm khí chém trúng:</color> {collision.name} gây {damage} sát thương.");
            }
            else
            {
                Debug.LogWarning("Chạm trúng Enemy nhưng không tìm thấy script EnemyHealth!");
            }

            Explode();
            return;
        }

        // 2. Chạm vào Vật cản (Tường, thùng, vũng nước...)
        if ((collisionLayer & whatIsObstacle) != 0)
        {
            Debug.Log($"<color=white>Kiếm khí tan biến tại:</color> {collision.name}");
            Explode();
        }
    }

    void Explode()
    {
        // Bạn có thể thêm Particle System nổ ở đây tại transform.position
        Destroy(gameObject);
    }
}