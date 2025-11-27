using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Player : MonoBehaviour, IDamagable
{
    public float moveSpeed = 1f;
    public float playerCurrentHealth;
    public float playerHealthMax;

    [HideInInspector] public float originalMoveSpeed;
    private Coroutine slowEffectCoroutine;

    [SerializeField] private LevelSystem levelSystem;

    private Coroutine bleedEffectCoroutine;
    public float bleedDamagePerTick = 0.25f;
    public float bleedTickRate = 1f;

    public Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public Slider playerHealthbarSlider;

    public float invulnerabilityDuration;
    private bool isInvulnerable = false;
    private Color originalColor;

    private bool isDying = false;

    [SerializeField] private UIgameElements uiGameElements;
    [SerializeField] private Animator animator;

    Vector2 movement;

    private void Start()
    {
        playerCurrentHealth = playerHealthMax;
        originalMoveSpeed = moveSpeed;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        if (levelSystem == null)
        {
            levelSystem = GetComponent<LevelSystem>();
        }

        //if (levelSystem != null)
        //{
        //    levelSystem.OnLevelUp += OnPlayerLevelUp;
        //}
    }

    void Update()
    {
        if (isDying) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        if (movement.x != 0 || movement.y != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        playerHealthbarSlider.maxValue = playerHealthMax;
    }

    [System.Obsolete]
    private void FixedUpdate()
    {
        if (isDying) return;

        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.deltaTime);

        float horizontalInput = Input.GetAxisRaw("Horizontal");

        Vector3 currentScale = transform.localScale;

        if (horizontalInput > 0f)
        {
            currentScale.x = Mathf.Abs(currentScale.x);
        }
        else if (horizontalInput < 0f)
        {
            currentScale.x = -Mathf.Abs(currentScale.x);
        }

        transform.localScale = currentScale;
    }

    [System.Obsolete]
    public void TakeDamage(float damage, bool ignoreInvulnerability = false)
    {
        if ((isInvulnerable && !ignoreInvulnerability) || isDying)
        {
            return;
        }

        playerCurrentHealth -= damage;
        playerHealthbarSlider.value = playerCurrentHealth;

        StartCoroutine(FlashRedRoutine());

        if (!ignoreInvulnerability)
            StartCoroutine(InvulnerabilityRoutine());

        if (playerCurrentHealth <= 0)
        {
            isDying = true;
            moveSpeed = 0f;
            StartCoroutine(deathRoutine());
        }
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        isInvulnerable = false;
    }

    private IEnumerator FlashRedRoutine()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
        }
        yield return new WaitForSeconds(invulnerabilityDuration);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    //private void OnPlayerLevelUp(int newLevel)
    //{
    //    playerHealthMax += healthIncreasePerLevel;
    //    playerCurrentHealth = playerHealthMax;
    //    playerHealthbarSlider.maxValue = playerHealthMax;
    //    playerHealthbarSlider.value = playerCurrentHealth;

    //    moveSpeed += speedIncreasePerLevel;
    //    originalMoveSpeed = moveSpeed;
    //}

    // SLOW LOGICA
    public void ApplySlowEffect(float slowPercentage, float duration)
    {
        if (slowEffectCoroutine != null)
        {
            StopCoroutine(slowEffectCoroutine);
            moveSpeed = originalMoveSpeed;
        }
        if (uiGameElements != null)
        {
            uiGameElements.ShowSlowUI(duration);
        }
        slowEffectCoroutine = StartCoroutine(SlowEffectRoutine(slowPercentage, duration));
    }

    private IEnumerator SlowEffectRoutine(float slowPercentage, float duration)
    {
        float newSpeed = originalMoveSpeed * (1f - slowPercentage);
        moveSpeed = newSpeed;
        yield return new WaitForSeconds(duration);
        moveSpeed = originalMoveSpeed;
        slowEffectCoroutine = null;
    }

    // BLEED LOGICA
    [System.Obsolete]
    public void ApplyBleedEffect(float duration)
    {
        if (bleedEffectCoroutine != null)
        {
            StopCoroutine(bleedEffectCoroutine);
        }
        if (uiGameElements != null)
        {
            uiGameElements.ShowBleedUI(duration);
        }
        bleedEffectCoroutine = StartCoroutine(BleedEffectRoutine(duration));
    }

    [System.Obsolete]
    private IEnumerator BleedEffectRoutine(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            TakeDamage(bleedDamagePerTick, true);
            yield return new WaitForSeconds(bleedTickRate);
            elapsed += bleedTickRate;
        }
        bleedEffectCoroutine = null;
    }

    [System.Obsolete]
    private IEnumerator deathRoutine()
    {
        spriteRenderer.color = originalColor;
        animator.SetBool("isRunning", false);
        animator.SetBool("isDead", true);
        yield return new WaitForSeconds(1.1f);
        Die("");
    }

    public void Die(string boolName)
    {
        gameObject.SetActive(false);
    }
}