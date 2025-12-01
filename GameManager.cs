using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private int score = 0;
    private int lives = 3;
    private GameObject player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddLives(int value)
    {
        lives += value;
        GameObject player = GameObject.FindWithTag("Player");

        if (lives <= 0)
        {
            Debug.Log("Game Over");
            lives = 0;
            Destroy(player);
           
        }
        Debug.Log("Lives = " +  lives);
       

    }

    public void AddScore(int value)
    {
        score += value;
        Debug.Log("Score: " + score);
    }
}

