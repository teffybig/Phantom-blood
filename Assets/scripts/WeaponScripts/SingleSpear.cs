using UnityEngine;

public class SingleSpear : MonoBehaviour
{
    public int weaponLevel;
    public float weaponDamage;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Player")
        {
            Physics2D.IgnoreCollision(collision, GetComponent<Collider2D>());
        }

        if (collision.CompareTag("Enemy"))
            {
            var enemy = collision.GetComponent<IDamagable>();
            if (enemy != null)
            {
                enemy.TakeDamage(weaponDamage);
                // Optionally, destroy the projectile on hit
                Destroy(this.gameObject);
            }
        }
    }
}
