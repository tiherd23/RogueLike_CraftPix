using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro; // BẮT BUỘC: Thêm dòng này để dùng được TextMesh Pro

public class SprintSkill : MonoBehaviour
{
    [Header("Cấu hình Kỹ năng")]
    public float sprintSpeedMultiplier = 1.8f;
    public float skillDuration = 2.5f;
    public float skillCooldown = 7f;
    public float manaCost = 25f;

    [Header("Tham chiếu")]
    public PlayerMovement movementScript;
    public PlayerMana manaScript;
    public Image cooldownOverlay;

    // ĐỔI DÒNG NÀY: Từ Text sang TMP_Text
    public TMP_Text cooldownText;

    private float originalSpeed;
    private bool isSprinting = false;
    private bool isOnCooldown = false;
    private float currentCooldown;

    void Start()
    {
        if (movementScript == null) movementScript = GetComponent<PlayerMovement>();
        if (manaScript == null) manaScript = GetComponent<PlayerMana>();

        originalSpeed = movementScript.moveSpeed;
        if (cooldownOverlay != null) cooldownOverlay.fillAmount = 0;
        if (cooldownText != null) cooldownText.text = "";
    }

    void Update()
    {
        if (isOnCooldown)
        {
            currentCooldown -= Time.deltaTime;
            UpdateCooldownUI();
            if (currentCooldown <= 0)
            {
                isOnCooldown = false;
                if (cooldownText != null) cooldownText.text = "";
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ActivateSkill();
        }
    }

    public void ActivateSkill()
    {
        if (isSprinting || isOnCooldown) return;

        if (manaScript != null && manaScript.UseMana(manaCost))
        {
            StartCoroutine(SprintRoutine());
        }
    }

    IEnumerator SprintRoutine()
    {
        isSprinting = true;
        movementScript.moveSpeed = originalSpeed * sprintSpeedMultiplier;
        yield return new WaitForSeconds(skillDuration);
        movementScript.moveSpeed = originalSpeed;
        isSprinting = false;

        isOnCooldown = true;
        currentCooldown = skillCooldown;
    }

    void UpdateCooldownUI()
    {
        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = currentCooldown / skillCooldown;

        if (cooldownText != null && currentCooldown > 0)
            cooldownText.text = Mathf.CeilToInt(currentCooldown).ToString();
    }
}