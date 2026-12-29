using UnityEngine;

public class EnemyGroupManager : MonoBehaviour
{
    [SerializeField] int[] enemyHealth = { 100, 30, 0, 75, 15 };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    private void ApplyDamage(int[] enemies)
    {
        for (int i = 0;  i < enemies.Length; i++)
        {
            if (enemies[i] > 0)
            {
                enemies[i]-= 25;
                if (enemies[i] < 0) {  enemies[i] = 0;}
            }
        }
    }
   
    private void ApplyHealing(int[] enemies)
    {
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] > 0)
            {
                enemies[i] += 10;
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


    private int ReturnLiving(int[] enemies)
    {
        int livingEnemies = 0; 

        for (int i = 0; enemies.Length > 0; i++)
        {
            if (CheckLiving(enemies[i]))
            {
                livingEnemies++;
            }
        }
        return livingEnemies;
    }

}
