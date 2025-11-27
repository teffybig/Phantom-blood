using System.Collections;
using UnityEngine;

public class batBehaviour : MonoBehaviour, IEnemyBehaviour
{
    #region Variables
    private EnemySO enemySO;
    private Transform playerPos;

    private bool canMove = true;
    private bool facingRight = false;

    private float nextActionTime = 0f;

    public UIgameElements uiGameElements;

    [SerializeField] private float bleedChance = 0.80f;
    #endregion

    #region General
    private void Awake()
    {
        playerPos = FindAnyObjectByType<Player>().transform;
    }
    #endregion

    #region Movement

    public void Move()
    {
        if (canMove)
        {
            transform.position = Vector2.MoveTowards(
            transform.position,
            playerPos.position,
            enemySO.enemySpeed * Time.deltaTime);

            if (playerPos.position.x > transform.position.x && !facingRight)
            {
                Flip();
            }
            else if (playerPos.position.x < transform.position.x && facingRight)
            {
                Flip();
            }

        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Time.time < nextActionTime) return;

        if (collision.gameObject.CompareTag("Player"))
        {

            float randomValue = Random.Range(0f, 1f);

            if (randomValue <= bleedChance)
            {
                if (collision.TryGetComponent<Player>(out var playerScript))
                {
                    playerScript.ApplyBleedEffect(4f);
                }
            }

            nextActionTime = Time.time + enemySO.attackCooldown;
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    #endregion

    public void Initialize(EnemySO enemyData)
    {
        enemySO = enemyData;
    }

    public void Movable(bool value)
    {
        canMove = value;
    }
}