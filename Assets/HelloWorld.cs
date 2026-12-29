using UnityEngine;

public class HelloWorld : MonoBehaviour
{
    public string playerName = "Azra";
    public int health = 100;
    public float speed = 5.5f;
    public bool isAlive = true;

    void Start()
    {
        Debug.Log(playerName + " has " + health + " health.");

        // Check the player's condition
        if (health <= 0)
        {
            Debug.Log("Game Over");
        }
        else if (health < 30)
        {
            Debug.Log("Low health!");
        }
        else
        {
            Debug.Log("Player is fine.");
        }
    }
}