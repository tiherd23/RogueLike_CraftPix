using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    [Header("Settings")]
    public float healAmount = 20f; // Số máu hồi lại

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem có phải Player chạm vào không
        if (other.CompareTag("Player"))
        {
            // Tìm script PlayerHealth trên Player
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                // Gọi hàm Heal (Bạn nhớ thêm hàm này vào PlayerHealth nhé)
                playerHealth.Heal(healAmount);

                Debug.Log("Đã nhặt thuốc! Hồi " + healAmount + " máu.");

                // Xóa bình thuốc sau khi nhặt
                Destroy(gameObject);
            }
        }
    }
}