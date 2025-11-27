using Unity.VisualScripting;
using UnityEngine;

public class WeaponWhip : MonoBehaviour, IWeaponBehaviour
{
    private WeaponSO weaponData;
    private Weapon owner;
    private BoxCollider2D weaponCollider;
    private SpriteRenderer spriteRenderer;
    private float totalDamage;

    [SerializeField] private Animator animator;

    private float cooldown;
    private float activeTimer;
    public void Initialize(WeaponSO weaponData, Weapon owner)
    {
        this.weaponData = weaponData;
        this.owner = owner;

        weaponCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
        }
    }

    //private void Update()
    //{
    //    cooldown -= Time.deltaTime;
    //    activeTimer -= Time.deltaTime;
    //    if (cooldown <= 0f)
    //    {
    //        cooldown = weaponData.weaponInterval;
    //        activeTimer = weaponData.weaponActiveTimer;
    //        animator.SetBool("isWhipping", true);
    //    }
    //    if (activeTimer <= 0f)
    //    {
    //        animator.SetBool("isWhipping", false);
    //    }
    //}
    public void Fire()
    {

        cooldown -= Time.deltaTime;
        activeTimer -= Time.deltaTime;
        float currentDamage = weaponData.weaponDamage;

        spriteRenderer.enabled = true;

        switch (owner.weaponData.weaponLevel)
        {
            case 1:
               //weaponData.weaponDamage = weaponData.weaponDamage;
                break;
            case 2:
                currentDamage += 1;
                break;
            case 3:
                currentDamage += 2;
                break;
        }

        if (cooldown <= 0f)
        {
            //cooldown = weaponData.weaponInterval;
            activeTimer = weaponData.weaponActiveTimer;
            animator.SetBool("isWhipping", true);
        }
        if (activeTimer <= 0f)
        {
            cooldown = weaponData.weaponInterval;
            animator.SetBool("isWhipping", false);
        }

        if (weaponCollider != null)
        {
            weaponCollider.enabled = true;
        }
        Debug.Log($"Whip fired! Damage: {currentDamage}");

        totalDamage = currentDamage;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if
            (collision.TryGetComponent<IDamagable>(out var damagable))
            {
                damagable.TakeDamage(totalDamage);
            }
        }
    }

    public void Deactivate()
    {
        spriteRenderer.enabled = false;
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
        }
    }

    public float GetModifiedCooldown(int weaponLevel)
    {
        float baseCooldown = weaponData.weaponInterval;
        float modifiedCooldown = baseCooldown;

        switch (owner.weaponData.weaponLevel)
        {
            //case 3:
            //    modifiedCooldown -= 0.5f;

            //    if (modifiedCooldown < 0.1f) modifiedCooldown = 0.1f;
            //    break;
        }

        return modifiedCooldown;
    }

    public float GetModifiedActiveTimer(int weaponLevel)
    {
        float baseActiveTimer = weaponData.weaponActiveTimer;
        float modifiedActiveTimer = baseActiveTimer;

        return modifiedActiveTimer; ;
    }
}
