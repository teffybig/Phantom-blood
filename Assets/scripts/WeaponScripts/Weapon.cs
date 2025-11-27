using UnityEngine;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    public WeaponSO weaponData;


    //public int weaponLevel = 1;
    //public int maxLevel = 1;

    private IWeaponBehaviour weaponBehaviour;

    public float cooldown;
    private float activeTimer;

    public List<GameObject> activeBibles = new List<GameObject>();
    //[SerializeField] private Animator animator;

    private void Awake()
    {
        weaponBehaviour = GetComponent<IWeaponBehaviour>();

        weaponBehaviour.Initialize(weaponData, this);
    }

    private void Update()
    {
        if (activeTimer > 0f)
        {
            activeTimer -= Time.deltaTime;

            if (activeTimer <= 0f)
            {
                weaponBehaviour.Deactivate();
                cooldown = weaponBehaviour.GetModifiedCooldown(weaponData.weaponLevel);
            }
        }
        else
        {
            cooldown -= Time.deltaTime;

            if (cooldown <= 0f)
            {
                weaponBehaviour.Fire();
                activeTimer = weaponBehaviour.GetModifiedActiveTimer(weaponData.weaponLevel);
            }
        }
    }

    public bool CanUpgrade() => weaponData.weaponLevel < weaponData.weaponMaxLevel;

    public int GetWeaponLevel() => weaponData.weaponLevel;

    public void Upgrade()
    {
        if (!CanUpgrade()) return;

        weaponData.weaponLevel++;
        Debug.Log($"{weaponData.weaponName} upgraded to level {weaponData.weaponLevel}");

    }

}
