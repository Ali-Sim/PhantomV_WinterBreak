using UnityEngine;

public class EnemyGroupManager : MonoBehaviour
{
    [SerializeField] int[] enemyHealth = { 100, 30, 0, 75, 15 };
    int totalHealth = 0;
     int livingEnemies = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       ApplyDamage();
       ApplyHealing();
        ReturnAllValues();
    }

    private void ApplyDamage()
    {
        for (int i = 0;  i < enemyHealth.Length; i++)
        {
            if (enemyHealth[i] > 0)
            {
                enemyHealth[i]-= 25;
                if (enemyHealth[i] < 0) {  enemyHealth[i] = 0;}
            }
        }
    }
   
    private void ApplyHealing()
    {
        for (int i = 0; i < enemyHealth.Length; i++)
        {
            if (enemyHealth[i] > 0)
            {
                enemyHealth[i] += 10;
            }
        }
    }

    private bool CheckLiving(int enemy)
    {
        if (enemy > 0)
        {
            return true;
        }

        else
        {
            return false;
        }
    }


    private int ReturnLiving()
    {
        for (int i = 0; i < enemyHealth.Length; i++)
        {
            if (CheckLiving(enemyHealth[i]))
            {
                livingEnemies++;
            }
        }
        return livingEnemies;
        
    }

    private int ReturnTotalHealth()
    {
        for (int i = 0; i < enemyHealth.Length; i++)
        {
            if (CheckLiving(enemyHealth[i]))
            {
                totalHealth += enemyHealth[i];
            }
        }
        return totalHealth;

    }

    private void ReturnAllValues()
    {

        Debug.Log("Total Living: " + ReturnLiving());
        Debug.Log("Total Health of All Enemies: " + ReturnTotalHealth());

        for (int i = 0; i < enemyHealth.Length; i++)
        {
          Debug.Log("Enemy " + i + " has " + enemyHealth[i]);
        }

    }

}
