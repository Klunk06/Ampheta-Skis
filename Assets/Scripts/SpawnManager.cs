using UnityEngine;
using System.Collections;
public class SpawnManager : MonoBehaviour
{
    public GameObject[] prefabs;
    public float spawnRange = 8f;
    private GameObject player;
    private PlayerController playerController;

    public float minSpawnTime = .3f;
    public float maxSpawnTime = 2f;
    
    public float heightRange = 0f;

    public float spawnPointX;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        
        StartCoroutine(SpawnRoutine());
    }
    void Update()
        {
            if(spawnRange!=0){spawnRange = playerController.movementRange;}
     
        }
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            spawnPointX = transform.position.x + Random.Range(-spawnRange, spawnRange);
            float spawnPointY = transform.position.y + Random.Range(0,heightRange);
            Vector3 spawnPoint = new Vector3(spawnPointX,spawnPointY,transform.position.z);

            float waitTime = Random.Range(minSpawnTime*(5/playerController.gameSpeed), maxSpawnTime*(5/playerController.gameSpeed));
            
            int randomPrefabIndex = Random.Range(0, prefabs.Length);

    
            yield return new WaitForSeconds(waitTime);

            Instantiate(prefabs[randomPrefabIndex], spawnPoint, prefabs[randomPrefabIndex].transform.rotation);
        }
    }

    
}
