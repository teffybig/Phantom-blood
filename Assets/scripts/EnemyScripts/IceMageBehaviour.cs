using System.Collections;
using UnityEngine;

public class IceMageBehaviour : MonoBehaviour, IEnemyBehaviour
{
    private EnemySO enemySO;
    private Transform playerPos;

    [SerializeField]
    private GameObject fireballPrefab;

    //private float fireRate = 2f;
    private float nextFireTime;

    [SerializeField]
    private float attackRange = 5f;

    private bool canMove = true;
    private bool isInAttackRange = false;
    private float sqrAttackRange;

    private bool facingRight = true;

    [SerializeField] private Animator animator;

    private void Awake()
    {
        playerPos = FindAnyObjectByType<Player>().transform;
        sqrAttackRange = attackRange * attackRange;
    }

    public void Move()
    {
        float sqrDistanceToPlayer = (playerPos.position - transform.position).sqrMagnitude;

        if (sqrDistanceToPlayer <= sqrAttackRange)
        {
            isInAttackRange = true;
            canMove = false;
            animator.SetBool("isIdle", true);
            Fire();
        }
        else
        {
            isInAttackRange = false;
            animator.SetBool("isIdle", false);
            canMove = true;
        }

        if (canMove)
        {
            transform.position = Vector2.MoveTowards(
            transform.position,
            playerPos.position,
            enemySO.enemySpeed * Time.deltaTime);
        }

        if (playerPos.position.x > transform.position.x && !facingRight)
        {
            Flip();
        }
        else if (playerPos.position.x < transform.position.x && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void Fire()
    {
        if (isInAttackRange && fireballPrefab != null && Time.time >= nextFireTime)
        {
            animator.SetBool("isHitting", true);

            Instantiate(fireballPrefab, transform.position, Quaternion.identity);

            nextFireTime = Time.time + enemySO.attackCooldown;

            Debug.Log("Mage vuurt ice attack!");
            StartCoroutine(ResetAttackTrigger());
        }
    }

    private IEnumerator ResetAttackTrigger()
    {
        // Pas de tijd aan de lengte van de aanvalsanimatie aan (bijv. 0.3 seconden)
        yield return new WaitForSeconds(0.4f);
        animator.SetBool("isHitting", false);
    }
    public void Initialize(EnemySO enemyData)
    {
        enemySO = enemyData;
    }

    public void Movable(bool value)
    {
        canMove = value;
    }
}