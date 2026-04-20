using UnityEngine;
using System.Collections.Generic; // Cần dòng này để dùng List

public class AttackArea : MonoBehaviour
{
    public float damage = 20f;
    // Danh sách lưu những quái đã trúng đòn trong lượt chém này
    private List<Collider2D> hitEnemies = new List<Collider2D>();

    // Hàm này sẽ được gọi mỗi khi bắt đầu một nhát chém mới
    private void OnEnable()
    {
        hitEnemies.Clear(); // Xóa danh sách cũ để chuẩn bị chém lượt mới
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu chạm vào quái VÀ quái này chưa bị chém trúng trong lượt này
        if (collision.CompareTag("Enemy") && !hitEnemies.Contains(collision))
        {
            EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                hitEnemies.Add(collision); // Ghi chú lại: "Con này ăn đòn rồi nhé!"
                Debug.Log("Đã vả trúng " + collision.name);
            }
        }
    }
}