using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamagable, IDroppable
{
    #region Variables
    public EnemySO enemyData;
    private IEnemyBehaviour enemyBehaviour;

    private bool canAffectPlayer = true;
    private float health;
    private float nextAttackTime = 0f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isDying = false;

    [SerializeField] private Animator animator;

    [Header("Dropping")]
    [SerializeField] private GameObject xpOrbPrefab;
    #endregion

    #region General
    private void Awake()
    {
        health = enemyData.enemyHealth;

        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        if (TryGetComponent<IEnemyBehaviour>(out enemyBehaviour))
        {
            enemyBehaviour.Initialize(enemyData);
        }
        else
            Debug.LogWarning("EnemyBehaviour not found on " + gameObject.name);
    }

    private void Update()
    {
        enemyBehaviour.Move();
    }

    private IEnumerator FlashRedRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
        }
        yield return new WaitForSeconds(0.2f);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isDying == true)
        {
            return;
        }

        if (collision.gameObject.tag == "Wall")
        {
            Physics2D.IgnoreCollision(collision, GetComponent<Collider2D>());
        }

        if (Time.time < nextAttackTime) return;

        if (collision.gameObject.CompareTag("Player") && canAffectPlayer)
        {
            if (collision.gameObject.TryGetComponent<IDamagable>(out var damagable))
            {
                animator.SetBool("isHitting", true);
                damagable.TakeDamage(enemyData.enemyDamage);
                nextAttackTime = Time.time + enemyData.attackCooldown;
                StartCoroutine(ResetAttackTrigger());
            }
        }

        
    }

    private IEnumerator ResetAttackTrigger()
    {
        yield return new WaitForSeconds(0.4f);
        animator.SetBool("isHitting", false);
    }
    #endregion

    #region Damage
    public void TakeDamage(float damage, bool ignoreInvulnerability = false)
    {
        StartCoroutine(FlashRedRoutine());

        if (canAffectPlayer)
        {
            health -= damage;
            if (health <= 0)
            {
                isDying = true;
                canAffectPlayer = false;
                enemyBehaviour.Movable(canAffectPlayer);

                DropXPOrb();

                StartCoroutine(deathRoutine());
            }
        }
    }

    private void DropXPOrb()
    {
        if (xpOrbPrefab != null)
        {
            GameObject newOrb = Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);

            if (newOrb.TryGetComponent<XPOrb>(out XPOrb orb))
            {
                // Zorgt ervoor dat de orb de juiste XP-waarde krijgt
                orb.SetXPValue(enemyData.xpDropAmount);
            }
        }
    }

    private IEnumerator deathRoutine()
    {
        animator.SetBool("isDead", true);
        yield return new WaitForSeconds(0.7f);
        Die("");
    }

    public void Die(string boolName)
    {
        if (GameObject.FindGameObjectWithTag("WaveSpawner") != null)
        {
            GameObject.FindGameObjectWithTag("WaveSpawner").GetComponent<WaveSpawner>().spawnedEnemies.Remove(gameObject);
        }
        Destroy(this.gameObject);
    }
    #endregion

    public bool IsDroppable()
    {
        throw new System.NotImplementedException();
    }
}