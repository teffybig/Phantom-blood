using UnityEngine;

public class XPOrb : MonoBehaviour
{
    // De hoeveelheid XP die deze Orb zal geven
    [SerializeField] private float xpValue = 1f;

    // Optioneel: snelheid waarmee de Orb naar de speler beweegt
    public float collectionSpeed = 10f;

    private LevelSystem playerLevelSystem;
    private bool isCollected = false;

    private void Start()
    {
        // Zoek de LevelSystem van de speler één keer bij het spawnen
        // (Zorg ervoor dat de Player GameObject de LevelSystem component heeft!)
        playerLevelSystem = FindObjectOfType<LevelSystem>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Controleer of het object de speler is en we nog niet bezig zijn met verzamelen
        if (collision.CompareTag("Player") && !isCollected)
        {
            Collect();
        }
    }

    private void Collect()
    {
        // Voorkom dubbele collectie
        isCollected = true;

        if (playerLevelSystem != null)
        {
            // Voeg de XP toe aan de speler
            playerLevelSystem.AddXP(xpValue);
        }

        // Vernietig de XP-orb
        Destroy(gameObject);
    }
    public void SetXPValue(float value)
    {
        xpValue = value;
    }

}