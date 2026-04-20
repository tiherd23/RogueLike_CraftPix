using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Cấu hình Sát thương")]
    public float damage = 10f;
    public float lifetime = 3f;

    [Header("Cấu hình Va chạm")]
    [Tooltip("Chọn Layer 'Obstacles' và bất kỳ Layer nào bạn muốn đạn nổ khi chạm vào.")]
    public LayerMask whatIsObstacle;

    void Start()
    {
        // Tự hủy sau một khoảng thời gian để tránh tràn bộ nhớ
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Kiểm tra va chạm với Player (Dùng Tag)
        if (collision.CompareTag("Player"))
        {
            PlayerHealth health = collision.GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log($"<color=red>Bùm!</color> Player trúng đạn, mất {damage} máu.");
            }

            // Chạm người là biến mất luôn
            Explode();
            return;
        }

        // 2. Kiểm tra va chạm với Vật cản (Dùng LayerMask - Rất nhanh)
        // Kiểm tra xem Layer của đối tượng chạm vào có nằm trong LayerMask đã chọn không
        if (((1 << collision.gameObject.layer) & whatIsObstacle) != 0)
        {
            Debug.Log($"<color=yellow>Chạm tường:</color> {collision.gameObject.name}");
            Explode();
        }
    }

    // Hàm xử lý khi đạn nổ/biến mất
    void Explode()
    {
        // Nếu sau này bạn có hiệu ứng nổ (Particle System), hãy sinh ra nó ở đây
        // Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}