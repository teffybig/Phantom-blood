using Unity.VisualScripting;
using UnityEngine;

public class BibleBehaviour : MonoBehaviour, IWeaponBehaviour
{
    private WeaponSO weaponData;
    private Weapon owner;

    public Transform player;
    public float rotatieSnelheid = 90f;
    public float radius = 2f;

    private float currentAngle = 0f;
    private float startAngle = 90f;


    [SerializeField] private Animator animator;

    private BoxCollider2D bibleCollider;
    private SpriteRenderer spriteRenderer;

    //private float cooldown;
    //private float activeTimer;

    public void Initialize(WeaponSO weaponData, Weapon owner)
    {
        this.weaponData = weaponData;
        this.owner = owner;

        bibleCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (bibleCollider != null)
        {
            bibleCollider.enabled = false;
        }
    }

    void Update()
    {
        if (player == null) return;

        currentAngle += rotatieSnelheid * Time.deltaTime;

        if (currentAngle >= 360f)
            currentAngle -= 360f;

        float rad = (currentAngle + startAngle) * Mathf.Deg2Rad;
        Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

        transform.position = (Vector2)player.position + offset;


    }

    public void Fire()
    {
        currentAngle = 0f;

        float currentDamage = weaponData.weaponDamage;

        spriteRenderer.enabled = true;

        switch (owner.weaponData.weaponLevel)
        {
            case 1:

                break;
            case 2:
                if (owner != null && owner.weaponData.projectile != null && owner.activeBibles.Count < 2)
                {
                    GameObject secondBible = Instantiate(owner.weaponData.projectile, player.position, Quaternion.identity);
                    BibleBehaviour bibleScript = secondBible.GetComponent<BibleBehaviour>();

                    bibleScript.Initialize(weaponData, owner);
                    bibleScript.player = player;
                    bibleScript.SetStartAngle(270f);

                    owner.activeBibles.Add(secondBible);
                }
                break;
            case 3:
                if (owner != null && owner.weaponData.projectile != null && owner.activeBibles.Count < 2)
                {
                    GameObject secondBible = Instantiate(owner.weaponData.projectile, player.position, Quaternion.identity);
                    BibleBehaviour bibleScript = secondBible.GetComponent<BibleBehaviour>();

                    bibleScript.Initialize(weaponData, owner);
                    bibleScript.player = player;
                    bibleScript.SetStartAngle(270f);

                    owner.activeBibles.Add(secondBible);
                }
                break;

        }

        if (bibleCollider != null)
        {
            bibleCollider.enabled = true;
        }
    }

    public void SetStartAngle(float angle)
    {
        startAngle = angle;
        currentAngle = angle;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if
            (collision.TryGetComponent<IDamagable>(out var damagable))
            {
                damagable.TakeDamage(weaponData.weaponDamage);
            }
        }
    }

    public void Deactivate()
    {
        spriteRenderer.enabled = false;

        if (bibleCollider != null)
        {
            bibleCollider.enabled = false;
        }
    }

    public float GetModifiedCooldown(int weaponLevel)
    {
        float baseCooldown = weaponData.weaponInterval;
        float modifiedCooldown = baseCooldown;

        switch (owner.weaponData.weaponLevel)
        {
            case 2:
                modifiedCooldown -= 1.5f;

                if (modifiedCooldown < 0.1f) modifiedCooldown = 0.1f;
                break;       
         case 3:
            modifiedCooldown -= 2.5f;

            if (modifiedCooldown < 0.1f) modifiedCooldown = 0.1f;
            break;
        }
        return modifiedCooldown;
    }

    public float GetModifiedActiveTimer(int weaponLevel)
    {
        float baseActiveTimer = weaponData.weaponActiveTimer;
        float modifiedActiveTimer = baseActiveTimer;

        switch (owner.weaponData.weaponLevel)
        {
            case 3:
                modifiedActiveTimer += 2f;

                if (modifiedActiveTimer < 0.1f) modifiedActiveTimer = 0.1f;
                break;
        }
        return modifiedActiveTimer;
    }

}
