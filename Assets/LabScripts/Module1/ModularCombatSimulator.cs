using UnityEngine;

public class ModularCombatSimulator : MonoBehaviour
{
    [SerializeField] int playerEnergy = 60;
    [SerializeField] int enemyHealth = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TryAttack(15, false, 20);
        TryAttack(20, true, 30);
        TryAttack(30, false, 15);
    }
        
    private bool CanAttack(int energy, int health, int cost)
    {
        return energy >= cost && health > 0;
    }

    private int CalculateDamage(int baseDamage, bool charged)
    {
        if (charged)
        {
            return baseDamage * 2;
        }

        else
        {
            return baseDamage;
        }
    }

    private void ConsumeEnergy(int energy)
    {
        playerEnergy -= energy;
    }

    private void ApplyDamage(int damageApplied)
    {
        enemyHealth -= damageApplied;
        if (enemyHealth < 0) { enemyHealth = 0; }
    }
  

    private void TryAttack(int baseDamage, bool charged, int energyCost)
    {
        if (CanAttack(playerEnergy, enemyHealth, energyCost))
        {
            int damage = CalculateDamage(baseDamage, charged);
            ApplyDamage(damage);
            ConsumeEnergy(energyCost);
            Debug.Log("Attack Successful, Energy Remaining: " + playerEnergy);
            Debug.Log("Enemy Health: " +  enemyHealth);
        }

        else
        {
            if (enemyHealth > 0)
            {
                Debug.Log("Insufficent Energy, Energy Remaining: " + playerEnergy);
                Debug.Log("Enemy Health: " + enemyHealth);
            }

            else
            {
                Debug.Log("Enemy is defeated, Energy Remaining: " + playerEnergy);
                Debug.Log("Enemy Health: " + enemyHealth);
            }
        }
    }
}
