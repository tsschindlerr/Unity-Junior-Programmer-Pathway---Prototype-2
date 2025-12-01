using Unity.VisualScripting;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    public float spawnRangeX = 9.5f;
    public float spawnPosZ = 20;
    public float spawnPosX = 22.5f;
    public float spawnRangeZ = 9.5f;
    public float startDelay = 2;
    public float spawnInterval = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void SpawnRandomAnimal()
    {
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);
        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);

        Vector3 spawnPosRight = new Vector3(spawnPosX, 0, Random.Range(2, spawnRangeZ));
        Vector3 rotationRight = new Vector3(0, -90, 0);
        Instantiate(animalPrefabs[animalIndex], spawnPosRight, Quaternion.Euler(rotationRight));

        Vector3 spawnPosLeft = new Vector3(-spawnPosX, 0, Random.Range(2, spawnRangeZ));
        Vector3 rotationLeft = new Vector3(0, 90, 0);
        Instantiate(animalPrefabs[animalIndex], spawnPosLeft, Quaternion.Euler(rotationLeft));
    }
}

