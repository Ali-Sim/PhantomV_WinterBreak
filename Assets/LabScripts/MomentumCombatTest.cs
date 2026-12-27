using UnityEngine;

public class MomentumCombatTest : MonoBehaviour
{
    [SerializeField] int energy = 60;
    [SerializeField] bool isGrounded = false;
    [SerializeField] bool isGrappling = true;
    [SerializeField] bool isStunned = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        if ((isGrounded || isGrappling) && !isStunned)
        {
            if (energy >= 60)
            {
                energy -= 40;
                Debug.Log("Charged Attack Performed, Energy is: " + energy);
            }
            else if (energy >= 25)
            {
                energy -= 25;
                Debug.Log("Quick Attack Performed, Energy is: " + energy);
            }
            else
            {
                Debug.Log("Insufficent energy for an attack");
            }
        }

        else
        {
            Debug.Log("Player is not able to attack due to position or stun");
        }

    }
}
