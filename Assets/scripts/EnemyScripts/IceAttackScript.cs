using System.Collections;
using UnityEngine;

public class IceAttackScript : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxLifetime;
    [SerializeField] private float slowPercentage;
    [SerializeField] private float slowDuration;

    private Vector3 targetPosition;
    private Vector2 moveDirection;
    private BoxCollider2D boxCollider;
    private bool isMoving = true;

    [SerializeField] private Animator animator;

    private void Start()
    {
        boxCollider = GetComponent<BoxCollider2D>();

        Transform playerPos = FindAnyObjectByType<Player>()?.transform;
        if (playerPos != null)
        {
            targetPosition = playerPos.position;
            moveDirection = (targetPosition - transform.position).normalized;

            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        }
        else
        {
            isMoving = false;
        }

        Invoke("StartSelfDestructCoroutine", maxLifetime);
    }

    private void Update()
    {
        if (isMoving)
        {
            transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("ice atack hit player");
            isMoving = false;
            StartCoroutine(DestroyIceAttack());
            if (collision.gameObject.TryGetComponent<IDamagable>(out var damagable))
            {
                damagable.TakeDamage(2);
            }
        }
        if (collision.gameObject.TryGetComponent<Player>(out var playerScript))
        {
            playerScript.ApplySlowEffect(slowPercentage, slowDuration);
        }
    }

    private IEnumerator DestroyIceAttack()
    {
        animator.SetBool("isHit", true);
        yield return new WaitForSeconds(0.3f);
        Destroy(this.gameObject);
    }

    private void StartSelfDestructCoroutine()
    {
        StartCoroutine(DestroyIceAttack());
    }

}
