using UnityEngine;

public class VampireAI : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float detectionRange = 12f;
    public float targetDistance = 6f; // Khoảng cách lý tưởng để bắn
    public float distanceBuffer = 1f; // Độ lệch để tránh giật hình

    [Header("Attack Settings")]
    public GameObject beamPrefab;    // Kéo Prefab tia vàng vào đây
    public float beamSpeed = 12f;
    public float attackRate = 2f;    // Thời gian hồi chiêu
    public float damage = 10f;       // <--- ĐÃ BỔ SUNG: Để BSPDungeonGenerator có thể truy cập và tăng theo Stage
    private float nextAttackTime;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveDir;

    private float orbitDirection = 1f;
    private float orbitChangeTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        rb.gravityScale = 0;
        rb.freezeRotation = true;
        orbitChangeTimer = Random.Range(2f, 4f);
    }

    void Update()
    {
        if (player == null) return;

        // --- Kiểm tra xem Player đã chết chưa ---
        PlayerHealth pHealth = player.GetComponent<PlayerHealth>();
        if (pHealth != null && pHealth.currentHealth <= 0)
        {
            moveDir = Vector2.zero;
            if (anim != null) anim.SetFloat("Speed", 0f);
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        Vector2 dirToPlayer = (player.position - transform.position).normalized;

        if (distance < detectionRange)
        {
            anim.SetFloat("Horizontal", dirToPlayer.x);
            anim.SetFloat("Vertical", dirToPlayer.y);

            HandleMovement(distance, dirToPlayer);

            if (Time.time >= nextAttackTime)
            {
                anim.SetTrigger("Attack");
                nextAttackTime = Time.time + attackRate;
            }
        }
        else
        {
            moveDir = Vector2.zero;
            anim.SetFloat("Speed", 0f);
        }
    }

    void HandleMovement(float distance, Vector2 dirToPlayer)
    {
        orbitChangeTimer -= Time.deltaTime;
        if (orbitChangeTimer <= 0)
        {
            orbitDirection *= -1;
            orbitChangeTimer = Random.Range(2f, 5f);
        }

        if (distance > targetDistance + distanceBuffer)
        {
            moveDir = dirToPlayer;
        }
        else if (distance < targetDistance - distanceBuffer)
        {
            moveDir = -dirToPlayer;
        }
        else
        {
            moveDir = new Vector2(-dirToPlayer.y, dirToPlayer.x) * orbitDirection;
        }

        anim.SetFloat("Speed", moveDir.magnitude);
    }

    void FixedUpdate()
    {
        if (moveDir != Vector2.zero)
        {
            rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // HÀM QUAN TRỌNG: Gọi từ Animation Event
    public void Shoot()
    {
        if (player == null || beamPrefab == null) return;

        PlayerHealth pHealth = player.GetComponent<PlayerHealth>();
        if (pHealth != null && pHealth.currentHealth <= 0) return;

        Vector2 direction = (player.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angle - 45f);

        GameObject beam = Instantiate(beamPrefab, transform.position, rotation);

        // --- ĐÃ BỔ SUNG: Truyền sát thương từ Vampire sang viên đạn (Projectile) ---
        Projectile projectileScript = beam.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.damage = this.damage;
        }

        Rigidbody2D beamRb = beam.GetComponent<Rigidbody2D>();
        if (beamRb != null)
        {
            beamRb.linearVelocity = direction * beamSpeed;
        }
    }
}