using UnityEngine;

public class WalkerBehaviour: MonoBehaviour, IEnemyBehaviour
{
    #region Variables
    private EnemySO enemySO;
    private Transform playerPos;

    private bool canMove = true;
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

    private bool facingRight = true;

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
