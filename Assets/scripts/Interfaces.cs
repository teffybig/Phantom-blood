
using static Scriptableobjects;

public interface IDamagable
{
    void TakeDamage(float damage, bool ignoreInvulnerability = false);
    void Die(string boolName);
}

    public interface Idroppable
{
    void Drop();
}
    
    public interface IEnemyBehaviour
{
    void Initialize(EnemySO enemyData);
    void Move();
    void Movable(bool value);
}

public interface IWeaponBehaviour
{
    void Initialize(WeaponSO weaponData, Weapon owner);
    void Fire();
    void Deactivate();

    float GetModifiedCooldown(int weaponLevel);
    float GetModifiedActiveTimer(int weaponLevel);
}