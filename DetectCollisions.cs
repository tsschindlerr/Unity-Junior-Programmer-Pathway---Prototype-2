using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.AddLives(-1);

        }
        else
        {
            
            AnimalHunger hunger = other.GetComponentInParent<AnimalHunger>();

            if (hunger != null)
            {
                hunger.FeedAnimal(1); 
                Destroy(gameObject);  
            }
        }
    }
}

