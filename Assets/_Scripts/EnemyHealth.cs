using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyHealth : MonoBehaviour
{
    [Header("Cấu hình Máu")]
    public float maxHealth = 50f;
    private float currentHealth;

    [Header("Cấu hình Cái chết")]
    [Tooltip("Tích vào để biến mất (Vampire), bỏ tích để để lại xác (Orc)")]
    public bool destroyOnDeath = true;
    public float timeUntilDestroy = 1.5f;

    [Header("Rơi đồ (Drops)")]
    public GameObject potionPrefab;
    [Range(0f, 1f)] public float dropChance = 0.3f;

    private Animator anim;
    private Rigidbody2D rb;
    private Collider2D coll;
    private bool isDead = false;

    public bool IsDead() => isDead;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (anim != null) anim.SetTrigger("Die");

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        if (coll != null) coll.enabled = false;
        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
        gameObject.tag = "Untagged";

        MonoBehaviour[] allScripts = GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour s in allScripts)
        {
            if (s != this) s.enabled = false;
        }

        DropItem();

        BSPDungeonGenerator generator = Object.FindFirstObjectByType<BSPDungeonGenerator>();
        if (generator != null)
        {
            generator.OnEnemyDefeated();
        }

        if (destroyOnDeath)
        {
            Destroy(gameObject, timeUntilDestroy);
        }
        else
        {
            if (rb != null) rb.simulated = false;
        }
    }

    // --- CẬP NHẬT: Hàm rơi vật phẩm có đăng ký dọn dẹp ---
    void DropItem()
    {
        if (potionPrefab != null && Random.value <= dropChance)
        {
            // 1. Sinh ra bình thuốc
            GameObject item = Instantiate(potionPrefab, transform.position, Quaternion.identity);

            // 2. TÌM GENERATOR VÀ ĐĂNG KÝ VẬT PHẨM VỪA RƠI
            BSPDungeonGenerator generator = Object.FindFirstObjectByType<BSPDungeonGenerator>();
            if (generator != null)
            {
                generator.RegisterDroppedItem(item);
            }

            Debug.Log("<color=yellow>" + gameObject.name + " đã rơi ra Potion và đã đăng ký quản lý!</color>");
        }
    }
}