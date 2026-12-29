
using UnityEngine;

public class ArenaSimulator : MonoBehaviour
{
    [SerializeField] int playerHealth = 100;
    [SerializeField] int energy = 35;
    [SerializeField] int enemyHealth = 100;
    [SerializeField] int energyCost = 10;
    [SerializeField] int lightAttackDamage = 15;
    [SerializeField] int chargedAttackDamage = 20;
    [SerializeField] int energyCostMultiplier = 3;
    [SerializeField] int recoveredEnergy = 15;
    private bool GameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RoundRunner();
    }

    // Update is called once per frame
    
    private int ChoosePlayerAction(int energy)
    {
        if (energy >= 30)
        {
            return 2;
        }

        else if (energy >= 10)
        {
            return 1;
        }

        return 0;
    }

    private int PredictDamage(int enemyHealth, int damageApplied)
    {
       int predictedDamage = (enemyHealth -= damageApplied);
        if (predictedDamage < 0) { predictedDamage = 0; }
        return predictedDamage;
    }

    private void ApplyDamage(int damageApplied)
    {
        enemyHealth -= damageApplied;
        if (enemyHealth < 0) { enemyHealth = 0; }
        
    }

    private void ExpendEnergy(int energyCost)
    {
        energy -= energyCost;
        if (energy < 0) { energy = 0; }
    }

    private void Recover(int recoveredEnergy)
    {
        if (energy < 60)
        {
            energy += recoveredEnergy;
            if (energy > 60) { energy = 60; } 
        }
    }

    private void PerformLighAttack(int damageApplied)
    {
        ApplyDamage(damageApplied);
    }

    private void PerformHeavyAttack(int damageApplied)
    {
        ApplyDamage(damageApplied * 2);
    }

    private void RoundRunner()
    {
        for (int round = 1; round <= 5; round++)
        {
            if (GameOver) { break; }
               
                int playerAction = ChoosePlayerAction(energy);

                switch (playerAction)
                {
                    case 0:
                        Recover(recoveredEnergy);
                        Debug.Log("Recovering Energy");
                        Debug.Log("Enemy Health: " + enemyHealth);
                        Debug.Log("Energy: " + energy);
                        break;

                    case 1:
                        Debug.Log("Predicted Enemy Health After Attack: " + PredictDamage(enemyHealth, lightAttackDamage));
                        ExpendEnergy(energyCost);
                        PerformLighAttack(lightAttackDamage);
                        Debug.Log("Enemy Health: " + enemyHealth);
                        Debug.Log("Energy: " + energy);
                        break;

                    case 2:
                        Debug.Log("Predicted Enemy Health After Attack: " + PredictDamage(enemyHealth, chargedAttackDamage * 2));
                        ExpendEnergy(energyCost * energyCostMultiplier);
                        PerformHeavyAttack(chargedAttackDamage);
                        Debug.Log("Enemy Health: " + enemyHealth);
                        Debug.Log("Remaing Energy After Attack: " + energy);
                        break;

                }



                if (enemyHealth > 0)
                {
                    playerHealth -= 12;
                    if (playerHealth <= 0) {  playerHealth = 0; Debug.Log("Player Defeated!!"); GameOver = true; break; }
                    
                }

                else
                {
                    Debug.Log("Enemy Defeated!");
                    enemyHealth = 0;
                    GameOver = true;
                    break; 
                }

            if (!GameOver) { Recover(5); }
            Debug.Log("Round Complete!");
            Debug.Log("Player Health: " + playerHealth);
            Debug.Log("Enemy Health: " + enemyHealth);
            Debug.Log("Energy Remaining: " + energy);
        }
    }

}
