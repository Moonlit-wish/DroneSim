using UnityEngine;

[CreateAssetMenu(fileName = "CombatConfig", menuName = "DroneSim/Combatconfig")]
public class CombatConfig : ScriptableObject
{
    [Header("Player 드론설정")]
    [Min(0f)] public float maxHealth = 100;
    [Min(5f)] public float damage = 5f;
    [Min(0.1f)] public float fireRate = 0.3f;
    [Min(10f)] public float range = 10f;
    [Min(0f)] public float magineSize = 300;
    [Min(0f)] public float reServeAmmo = 30;
    [Min(0f)] public float collisonDamage = 4;
    [Min(0f)] public float collisonCooldown = 3;
    
    [Header("상승 & 하강")]
    [Min(0f)] public float maxClimbSpeed = 3f;
    [Min(0f)] public float climbGain = 4f;
    [Min(0f)] public float maxLift = 20f;

    [Header("기울기 & 회전")]
    [Range(0f, 45f)] public float maxTiltAngle = 20f;
    [Min(0f)] public float tiltGain = 6f;
    [Min(0f)] public float maxYawSpeed = 90f;

    [Header("충돌")]
    [Min(0f)] public float crashSpeed = 2f;
}   
