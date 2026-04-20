using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class OrcAI : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float detectionRange = 10f;
    public float stoppingDistance = 1.2f;
    public float retreatDistance = 3.5f;

    [Header("Avoidance Settings")]
    public LayerMask obstacleLayer;
    public float checkDistance = 1.2f;
    public float checkRadius = 0.4f;

    [Header("Attack Settings")]
    public float attackDamage = 20f;
    public float attackRate = 2f;
    public float attackRange = 1f;
    public float attackOffset = 0.8f;
    public LayerMask playerLayer;

    private float nextAttackTime;
    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 moveDir;
    private Vector2 lastMoveDir;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Dynamic;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        // --- BỔ SUNG: Kiểm tra xem Player đã chết chưa ---
        PlayerHealth pHealth = player.GetComponent<PlayerHealth>();
        if (pHealth != null && pHealth.currentHealth <= 0)
        {
            // Nếu Player chết, Orc đứng yên và dừng diễn hoạt di chuyển
            moveDir = Vector2.zero;
            if (anim != null) anim.SetFloat("Speed", 0f);
            return; // Thoát hàm, không chạy các logic đuổi theo hay chém nữa
        }
        // ------------------------------------------------

        float distance = Vector2.Distance(transform.position, player.position);
        Vector2 dirToPlayer = (player.position - transform.position).normalized;

        if (distance < detectionRange)
        {
            HandleAction(distance, dirToPlayer);
        }
        else
        {
            moveDir = Vector2.zero;
            anim.SetFloat("Speed", 0f);
        }

        anim.SetFloat("MoveX", dirToPlayer.x);
        anim.SetFloat("MoveY", dirToPlayer.y);
    }

    void HandleAction(float distance, Vector2 dirToPlayer)
    {
        Vector2 desiredDir = Vector2.zero;

        if (Time.time < nextAttackTime)
        {
            if (distance < retreatDistance) desiredDir = -dirToPlayer;
        }
        else
        {
            if (distance > stoppingDistance) desiredDir = dirToPlayer;
            else
            {
                moveDir = Vector2.zero;
                anim.SetFloat("Speed", 0f);
                anim.SetTrigger("Attack");
                nextAttackTime = Time.time + attackRate;
                return;
            }
        }

        if (desiredDir != Vector2.zero)
        {
            moveDir = GetAvoidanceDir(desiredDir);
            anim.SetFloat("Speed", 1f);
            if (Time.time >= nextAttackTime) lastMoveDir = moveDir;
        }
        else
        {
            moveDir = Vector2.zero;
            anim.SetFloat("Speed", 0f);
        }
    }

    Vector2 GetAvoidanceDir(Vector2 targetDir)
    {
        RaycastHit2D hit = Physics2D.CircleCast(transform.position, checkRadius, targetDir, checkDistance, obstacleLayer);

        if (hit.collider != null)
        {
            Vector2 leftDir = new Vector2(-targetDir.y, targetDir.x);
            Vector2 rightDir = new Vector2(targetDir.y, -targetDir.x);

            bool leftBlocked = Physics2D.Raycast(transform.position, leftDir, checkDistance, obstacleLayer);

            return leftBlocked ? rightDir : leftDir;
        }

        return targetDir;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveDir * moveSpeed;
    }

    public void MeleeDamageEvent()
    {
        Vector2 attackPoint = (Vector2)transform.position + lastMoveDir.normalized * attackOffset;
        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint, attackRange, playerLayer);

        if (hitPlayer != null)
        {
            PlayerHealth health = hitPlayer.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(attackDamage);
            Debug.Log("<color=red>Orc đã chém trúng!</color>");
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + (Vector3)moveDir * checkDistance, checkRadius);

        Vector2 previewPos = (Vector2)transform.position + lastMoveDir.normalized * attackOffset;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(previewPos, attackRange);
    }
}