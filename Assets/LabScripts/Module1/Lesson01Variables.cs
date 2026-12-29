using UnityEngine;

public class Lesson01Variables : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string playerName = "Phantom";
        int coins = 10;
        float movementSpeed = 5.5f;
        bool isGrounded = true;

        Debug.Log(playerName);
        Debug.Log(coins);
        Debug.Log(movementSpeed);
        Debug.Log(isGrounded);

        coins += 5;

        Debug.Log(coins);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
