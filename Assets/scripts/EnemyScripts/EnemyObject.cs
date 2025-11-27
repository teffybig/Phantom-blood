using UnityEngine;
using static Scriptableobjects;
[CreateAssetMenu(fileName = "Enemy", menuName = "ScriptableObjects / Enemy", order = 1)]
public class EnemySO : ScriptableObject
    {
        public string enemyName;
        public GameObject enemySprite;  

        public float enemyDamage;
        public float attackCooldown; 
        public int enemyHealth;
        public float enemySpeed;
        public int xpDropAmount;
        public float enemyItemDropped;
    }
