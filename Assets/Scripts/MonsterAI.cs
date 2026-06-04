using UnityEngine;
using UnityEngine.UI;

public class MonsterAI : MonoBehaviour
{
    public float detectionRange = 4.5f;
    public float stopChaseRange = 6f;
    public float attackRange = 2f;

    public float attackCooldown = 1.5f;
    private float nextAttackTime = 0f;

    public float speed = 1.5f;
    public float patrolSpeed = 1.5f;
    public float returnSpeed = 1.5f;

    public LayerMask obstacleLayer;

    public GameObject gameOverUI;
    public Image fadePanel;
    public float fadeDuration = 1.5f;

    private Animator anim;
    private bool facingRight = false;

    // Patrol system
    public Transform[] patrolPoints;
    private int patrolIndex = 0;

    private Transform player;
    private PlayerController playerController;
    public HealthManager healthManager;
    private Vector3 startPosition;

    private bool isGameOver = false;

    enum State { Patrol, Chase, Return }
    State currentState;

    void Start()
    {
        startPosition = transform.position;
        anim = GetComponent<Animator>();
        anim.SetBool("isWalking", true);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            playerController = playerObj.GetComponent<PlayerController>();
        }
        else
            Debug.LogError("Player not found! Tag it as 'Player'");

        currentState = State.Patrol;

        // reset fade
        if (fadePanel != null)
        {
            Color c = fadePanel.color;
            fadePanel.color = new Color(c.r, c.g, c.b, 0f);
        }
    }

    void Update()
    {
        if (isGameOver || player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);
        bool canSeePlayer = CanSeePlayer(distance);

        if (distance <= attackRange && playerController != null && !playerController.isHidden)
        {
            if (Time.time >= nextAttackTime)
            {
                healthManager.TakeDamage(Random.Range(7, 15));
                nextAttackTime = Time.time + attackCooldown;

                if (healthManager.healthAmount <= 0) { TriggerGameOver(); return; }
            }
        }

        switch (currentState)
        {
            case State.Patrol:
                Patrol();

                if (distance < detectionRange && canSeePlayer)
                {
                    currentState = State.Chase;
                }
                break;

            case State.Chase:

                if (distance > stopChaseRange || !canSeePlayer)
                {
                    currentState = State.Return;
                    break;
                }

                ChasePlayer();
                break;

            case State.Return:
                if (patrolPoints.Length == 0)
                { 
                    currentState = State.Patrol;
                    break;
                }

                Transform returnTarget = patrolPoints[patrolIndex];
                ReturnToPath(returnTarget);

                if (Vector2.Distance(transform.position, returnTarget.position) < 0.05f)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    currentState = State.Patrol;
                }

                if (distance < detectionRange && canSeePlayer)
                {
                    currentState = State.Chase;
                }

                break;
        }
    }

    // PATROL SYSTEM
    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Transform target = patrolPoints[patrolIndex];

        FaceTarget(target.position.x);

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            patrolSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        }
    }

    // CHASE
    void ChasePlayer()
    {
        FaceTarget(player.position.x);

        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );
    }

    // RETURN
    void ReturnToPath(Transform target)
    {
        FaceTarget(target.position.x);

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            returnSpeed * Time.deltaTime
        );
    }

    // VISIBILITY CHECK
    bool CanSeePlayer(float distance)
    {
        if (playerController != null && playerController.isHidden) return false;

        if (distance > detectionRange) return false;

        Vector2 direction = (player.position - transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            detectionRange,
            obstacleLayer
        );

        return hit.collider == null;
    }

    // GAME OVER + FADE
    void TriggerGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        StartCoroutine(FadeThenGameOver());
    }

    System.Collections.IEnumerator FadeThenGameOver()
    {
        float t = 0f;
        Color baseColor = fadePanel != null ? fadePanel.color : Color.black;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);

            if (fadePanel != null)
                fadePanel.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }

        Time.timeScale = 0f;

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        if (player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            player.GetComponent<MonoBehaviour>().enabled = false; // disables movement script
        }
    }

    private void Flip()
    { 
        facingRight = !facingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    private void FaceTarget(float targetX)
    {
        if (targetX > transform.position.x && !facingRight) Flip();
        else if (targetX < transform.position.x && facingRight) Flip();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, stopChaseRange);
    }
}