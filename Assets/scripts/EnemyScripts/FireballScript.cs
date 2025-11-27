using System.Collections;
using UnityEngine;

public class FireballScript : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed;
    [SerializeField] private float maxLifetime;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionSize;
    [SerializeField] private float colliderSize;
    [SerializeField] private float explosionDuration;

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

        Invoke("Explode", maxLifetime);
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
            StartCoroutine(DestroyFireBall());
            isMoving = false;
            Explode();
            if (collision.gameObject.TryGetComponent<IDamagable>(out var damagable))
            {
                damagable.TakeDamage(2);
            }

        }
    }


    public void Explode()
    {
        isMoving = false;
        animator.SetBool("isExplode", true);

        if (boxCollider != null)
        {
            boxCollider.size = new Vector2(colliderSize, colliderSize);
            //boxCollider.isTrigger = false;
        }

        transform.localScale = Vector3.one * explosionSize;

        Destroy(gameObject, explosionDuration);
    }

    private IEnumerator DestroyFireBall()
    {
        // Pas de tijd aan de lengte van de aanvalsanimatie aan (bijv. 0.3 seconden)
        yield return new WaitForSeconds(1f);
        Destroy(this.gameObject);
    }
}