using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Melee Attack Settings")]
    public GameObject attackArea;

    [Header("Ranged Attack Settings")]
    public GameObject beamPrefab;
    public Transform spawnPoint;
    public float autoAimRange = 10f;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveInput;
    private Vector2 lookDirection = Vector2.right; // Hướng nhìn hiện tại
    private bool isAttacking = false;
    private float lastBeamTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Cấu hình chuẩn cho Rigidbody 2D Top-down
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        if (attackArea != null) attackArea.SetActive(false);
    }

    void Update()
    {
        // 1. Lấy Input di chuyển liên tục
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // 2. CẬP NHẬT HƯỚNG NHÌN THỜI GIAN THỰC (Đã bỏ !isAttacking)
        // Điều này giúp Player xoay mặt theo quái ngay cả khi đang vung kiếm
        Transform nearestEnemy = FindNearestEnemy();

        if (nearestEnemy != null)
        {
            // Ưu tiên nhìn về phía quái (Auto-Aim)
            lookDirection = (nearestEnemy.position - transform.position).normalized;
        }
        else if (moveInput != Vector2.zero)
        {
            // Nếu không có quái, nhìn theo hướng di chuyển
            lookDirection = moveInput.normalized;
        }

        // 3. Cập nhật Animator & Vùng chém
        anim.SetFloat("Horizontal", lookDirection.x);
        anim.SetFloat("Vertical", lookDirection.y);
        anim.SetFloat("Speed", moveInput.sqrMagnitude); // Chân vẫn chạy khi chém

        UpdateAttackRotation();

        // 4. Bắt lệnh chém (Chỉ cho phép bấm chém khi không trong trạng thái chém cũ)
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J)) && !isAttacking)
        {
            StartAttackSequence();
        }
    }

    void FixedUpdate()
    {
        // Di chuyển không bao giờ bị khựng lại
        rb.MovePosition(rb.position + moveInput.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    // --- HÀM TÌM QUÁI GẦN NHẤT ---
    Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closest = null;
        float minDistance = autoAimRange;
        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDistance) { minDistance = dist; closest = enemy.transform; }
        }
        return closest;
    }

    void UpdateAttackRotation()
    {
        if (attackArea == null) return;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        attackArea.transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void StartAttackSequence()
    {
        isAttacking = true;
        anim.SetTrigger("Attack");
    }

    // --- CÁC HÀM GỌI BỞI ANIMATION EVENTS ---

    public void StartAttackHitbox()
    {
        if (attackArea != null) attackArea.SetActive(true);
    }

    public void SpawnSwordBeam()
    {
        // Chống bắn 2 kiếm khí cùng lúc do lỗi Blend Tree
        if (Time.time - lastBeamTime < 0.1f) return;
        lastBeamTime = Time.time;

        if (beamPrefab == null) return;

        // Sinh ra tại spawnPoint (đầu kiếm) hoặc tâm player
        Vector3 pos = (spawnPoint != null) ? spawnPoint.position : transform.position;
        GameObject beamGO = Instantiate(beamPrefab, pos, Quaternion.identity);

        SwordBeam beamScript = beamGO.GetComponent<SwordBeam>();
        if (beamScript != null)
        {
            // Bắn theo lookDirection mới nhất (vừa cập nhật ở Update)
            beamScript.Setup(lookDirection);
        }
    }

    public void EndAttackHitbox()
    {
        if (attackArea != null) attackArea.SetActive(false);
    }

    public void FinishAttackAnimation()
    {
        isAttacking = false;
    }
}