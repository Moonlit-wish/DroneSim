using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

[CreateAssetMenu(fileName = "Combatconfig", menuName = "Scriptable Objects/Combatconfig")]
public class CombatConfig : ScriptableObject
{
    [Header("Player 드론설정")]
    [Min(0f)] public float maxHealth = 100;
    [Min(5f)] public float damage = 5f;
    [Min(0.1f)] public float fireRate = 0.3f;
    [Min(100f)] public float range = 10f;
    [Min(0f)] public float magineSize = 300;
    [Min(0f)] public float reServeAmmo = 30;


    [Min(0f)] public float collisonDamage = 4;
    [Min(0f)] public float collisonCooldown = 3;
}   
