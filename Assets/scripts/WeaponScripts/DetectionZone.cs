using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DetectionZone : MonoBehaviour
{
    private Transform playerPos;

    private List<Transform> enemiesInRange = new List<Transform>();
    public Transform closestEnemy { get; private set; }
    public float distanceToClosestEnemy { get; private set; } = Mathf.Infinity;

    void Awake()
    {
        playerPos = FindAnyObjectByType<Player>().transform;
    }

    void Update()
    {
        if (enemiesInRange.Count > 0)
        {
            FindClosestEnemy();
        }
        else
        {
            closestEnemy = null;
            distanceToClosestEnemy = Mathf.Infinity;
        }
    }

    private void FindClosestEnemy()
    {
        float minDistance = Mathf.Infinity;
        Transform nearestEnemy = null;

        foreach (Transform enemy in enemiesInRange)
        {
            if (enemy == null) continue;

            float distance = Vector2.Distance(playerPos.position, enemy.position);

            if (playerPos == null) return;

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }
        closestEnemy = nearestEnemy;
        distanceToClosestEnemy = minDistance;

        if (closestEnemy != null)
        {
            Debug.Log($"Dichtstbijzijnde vijand: {closestEnemy.name} op {distanceToClosestEnemy:F2} afstand.");
        }
        else
        {
            Debug.Log("Geen vijand in de detectiezone.");
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if (!enemiesInRange.Contains(collision.transform.root))
            {
                enemiesInRange.Add(collision.transform.root);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            enemiesInRange.Remove(collision.transform.root);
        }
    }
}