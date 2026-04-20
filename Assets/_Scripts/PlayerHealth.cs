using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    private bool isDead = false;

    [Header("UI References")]
    public Image healthFill;
    public GameObject gameOverPanel;

    private Animator anim;

    void Start()
    {
        Time.timeScale = 1f;
        currentHealth = maxHealth;
        isDead = false;
        anim = GetComponent<Animator>();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateHealthUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
        if (currentHealth <= 0) Die();
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthFill != null) healthFill.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. Chạy Animation chết
        if (anim != null) anim.SetTrigger("Die");

        // 2. TẮT ĐIỀU KHIỂN: Vô hiệu hóa script di chuyển của bạn
        // Lưu ý: Thay "PlayerMovement" bằng tên chính xác script di chuyển của bạn
        MonoBehaviour moveScript = GetComponent("PlayerMovement") as MonoBehaviour;
        if (moveScript != null) moveScript.enabled = false;

        // 3. DỪNG VẬT LÝ: Biến thành vật thể tĩnh để không bị quái đẩy đi
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Dừng vận tốc
            rb.bodyType = RigidbodyType2D.Static; // Không cho bị tác động vật lý nữa
        }

        // 4. THAY ĐỔI TAG/LAYER: Để quái không còn nhận diện được mục tiêu
        gameObject.tag = "Untagged";
        gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");

        // 5. Gọi hàm đợi hiện bảng
        StartCoroutine(ShowGameOverRoutine());

        Debug.Log("Player đã chết. Đã vô hiệu hóa điều khiển và vật lý.");
    }

    IEnumerator ShowGameOverRoutine()
    {
        // Dùng Realtime để đếm đúng 5 giây thực tế
        yield return new WaitForSecondsRealtime(5f);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}