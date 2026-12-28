using UnityEngine;
using UnityEngine.UI;

public class HP : MonoBehaviour
{
    CombatConfig config;

    public Slider hp;
    public float maxHealth;
    public float currentHealth;
    void Setup(float health)
    {
        maxHealth = health;
        currentHealth = maxHealth;
    }

    void checkUp(float health)
    {
        if (hp != null)
        {
            hp.value = currentHealth / maxHealth;
        }

        void Damage(float damage)
        {
            if (maxHealth == 0 || currentHealth <= 0)
            {
                return;
            }
            currentHealth -= damage;
            if (currentHealth <= 0)
            {
                // 사망
            }
        }

       
    }
}