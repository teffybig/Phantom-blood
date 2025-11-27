using UnityEngine;

public class SpearBehaviour : MonoBehaviour, IWeaponBehaviour
{
    private WeaponSO weaponData;
    private Weapon owner;

    private DetectionZone detectionZone;
    //private Weapon weapon;
    public void Deactivate()
    {
        return;
    }

    private void Awake()
    {
        detectionZone = GetComponent<DetectionZone>();
    }

    public void Fire()
    {
        Transform target = detectionZone.closestEnemy;

        float launchSpeed = 12f;

        float currentCooldown = owner.cooldown;

        var tempSpear = Instantiate(weaponData.projectile, transform.position, Quaternion.identity);
        tempSpear.GetComponent<SingleSpear>().weaponDamage = weaponData.weaponDamage;
        //tempSpear.transform.rotation = Quaternion.AngleAxis(angle - 90, Vector3.forward);
        Rigidbody2D rb = tempSpear.GetComponent<Rigidbody2D>();

        switch (owner.weaponData.weaponLevel)
        {
            case 1:
                Debug.Log("Pieuwpieuww level 1");

                float randomAngleDegrees = Random.Range(0f, 360f);

                float randomAngleRadians = randomAngleDegrees * Mathf.Deg2Rad;
                Vector2 randomDirection = new Vector2(
                    Mathf.Cos(randomAngleRadians),
                    Mathf.Sin(randomAngleRadians)
                );

                rb.linearVelocity = randomDirection * launchSpeed;

                //tempSpear.transform.rotation = Quaternion.AngleAxis(randomAngleDegrees - 135, Vector3.forward);

                float angle = Mathf.Atan2(randomDirection.y, randomDirection.x) * Mathf.Rad2Deg;
                tempSpear.transform.rotation = Quaternion.AngleAxis(angle - 45, Vector3.forward);

                Destroy(tempSpear, weaponData.weaponActiveTimer);
                break;

            case 2:
                Debug.Log("Pieuwpieuww level 2");

                if (target == null)
                {
                    Destroy(tempSpear);
                    return;
                }

                Vector2 directionToTarget = (target.position - transform.position).normalized;

                rb.linearVelocity = directionToTarget * launchSpeed;

                float angle2 = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
                tempSpear.transform.rotation = Quaternion.AngleAxis(angle2 - 45, Vector3.forward);

                Destroy(tempSpear, weaponData.weaponActiveTimer);
                break;
            case 3:
                Debug.Log("Pieuwpieuww level 3");

                if (target == null) 
                {
                    Destroy(tempSpear);
                    return;
                }

                Vector2 directionToTarget3 = (target.position - transform.position).normalized;

                rb.linearVelocity = directionToTarget3 * launchSpeed;

                float angle3 = Mathf.Atan2(directionToTarget3.y, directionToTarget3.x) * Mathf.Rad2Deg;
                tempSpear.transform.rotation = Quaternion.AngleAxis(angle3 - 45, Vector3.forward);

                Destroy(tempSpear, weaponData.weaponActiveTimer);
                break;
        }

    }

    public float GetModifiedCooldown(int weaponLevel)
    {
        float baseCooldown = weaponData.weaponInterval;
        float modifiedCooldown = baseCooldown;

        switch (owner.weaponData.weaponLevel)
        {
            case 3:
                modifiedCooldown -= 1.5f;

                if (modifiedCooldown < 0.1f) modifiedCooldown = 0.1f;
                break;
        }
        return modifiedCooldown;
    }

    public float GetModifiedActiveTimer(int weaponLevel)
    {
        float baseActiveTimer = weaponData.weaponActiveTimer;
        float modifiedActiveTimer = baseActiveTimer;

        return modifiedActiveTimer;
    }

    public void Initialize(WeaponSO weaponData, Weapon owner)
    {
        this.weaponData = weaponData;
        this.owner = owner;
    }
}
