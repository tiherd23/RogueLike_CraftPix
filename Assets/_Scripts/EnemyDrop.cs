using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    public GameObject potionPrefab; // Kéo Prefab bình thuốc vào đây
    [Range(0f, 1f)] public float dropChance = 0.3f; // 30% cơ hội rơi ra

    public void DropItem()
    {
        // Tung xúc xắc xem có rơi đồ không
        if (Random.value <= dropChance && potionPrefab != null)
        {
            Instantiate(potionPrefab, transform.position, Quaternion.identity);
        }
    }
}