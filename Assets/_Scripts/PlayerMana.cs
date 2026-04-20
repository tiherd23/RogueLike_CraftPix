using UnityEngine;
using UnityEngine.UI;

public class PlayerMana : MonoBehaviour
{
    [Header("Mana Settings")]
    public float maxMana = 100f;
    public float currentMana;
    public float regenRate = 2f; // Tự hồi 2 mana mỗi giây

    [Header("UI Reference")]
    public Image manaFill; // Kéo thanh Mana_Fill (xanh dương) vào đây

    void Start()
    {
        currentMana = maxMana;
        UpdateManaUI();
    }

    void Update()
    {
        // Tự động hồi mana theo thời gian
        if (currentMana < maxMana)
        {
            currentMana += regenRate * Time.deltaTime;
            UpdateManaUI();
        }
    }

    // Hàm kiểm tra và trừ mana khi dùng skill
    public bool UseMana(float amount)
    {
        if (currentMana >= amount)
        {
            currentMana -= amount;
            UpdateManaUI();
            return true; // Đủ mana
        }

        Debug.Log("<color=blue>Không đủ Mana!</color>");
        return false; // Hết mana
    }

    public void RestoreMana(float amount)
    {
        currentMana = Mathf.Clamp(currentMana + amount, 0, maxMana);
        UpdateManaUI();
    }

    void UpdateManaUI()
    {
        if (manaFill != null)
            manaFill.fillAmount = currentMana / maxMana;
    }
}