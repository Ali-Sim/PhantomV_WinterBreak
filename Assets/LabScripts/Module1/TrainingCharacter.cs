using UnityEngine;

public class TrainingCharacter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string playerName = "Phantom";
        int health = 100;
        float movSpeed = 4.5f;
        int curAxes = 2;
        bool hasPowerUp = false;

        health += 20;
        movSpeed = movSpeed * 1.5f;
        curAxes++;
        hasPowerUp = true;

        Debug.Log("Character: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Movement Speed: " + movSpeed);
        Debug.Log("Available Axes: " + curAxes);
        Debug.Log("Power-up Active: " + hasPowerUp);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
