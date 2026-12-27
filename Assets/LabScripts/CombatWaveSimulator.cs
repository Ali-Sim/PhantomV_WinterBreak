using UnityEngine;

public class CombatWaveSimulator : MonoBehaviour
{

    [SerializeField] private int startingEnergy = 50;
    [SerializeField] private int numWaves = 3;
    [SerializeField] private int enemySlotsPerWave = 4;
    [SerializeField] private int energyCostPerAttack = 15;
    [SerializeField] private int totalEnemiesDefeated = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        for (int i = 1; i <= numWaves; i++)
        {
            for (int e = 1; e <= enemySlotsPerWave; e++)
            {
                if (e == 2)
                {
                    continue;
                }

                else
                {
                    if(startingEnergy >= energyCostPerAttack)
                    {
                        startingEnergy -= energyCostPerAttack;
                        totalEnemiesDefeated++;
                        Debug.Log("Wave " + i + ", Enemy " + e + " Defeated!");
                    }

                    else
                    {
                        Debug.Log("Insufficent Energy to defeat enemy, End of Wave");
                        break;
                    }
                }

            }


            if (i != numWaves)
            {
                while (startingEnergy < 30)
                {
                    startingEnergy += 10;
                }
                Debug.Log("New Energy: " + startingEnergy);
            }

            else
            {
                Debug.Log("Enemies Defeated: " + totalEnemiesDefeated);
                Debug.Log("Remaining Energy: " + startingEnergy);
            }

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
