using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "ScriptableObjects/Weapon", order = 1)]
public class WeaponSO : ScriptableObject
{
    public string weaponName;
    public float weaponDamage;
    public float weaponInterval;
    public float weaponActiveTimer;
    public GameObject projectile;
    public int weaponLevel;
    public int weaponMaxLevel;
}