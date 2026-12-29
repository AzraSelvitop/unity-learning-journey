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
    }
}