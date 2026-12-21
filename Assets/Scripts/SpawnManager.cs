using UnityEngine;
using System.Collections;
public class SpawnManager : MonoBehaviour
{
    public GameObject[] prefabs;
    public float spawnRange = 8f;

    private GameObject GameManager;
    private GameManager gameManager;

    public GameObject TimerHand;

    public float minSpawnTime = .3f;
    public float maxSpawnTime = 2f;
    
    public float heightRange = 0f;

    public float spawnPointX;

    public float gameSpeed = 0;
    void Start(){
        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>();        
    }
    void Update(){
        }

    public void StartSpawnRoutine(){
        StartCoroutine(SpawnRoutine());
        }

    IEnumerator SpawnRoutine(){
        while (gameManager.GameOn){
            gameSpeed = gameManager.gameSpeed;
            
            spawnPointX = transform.position.x + Random.Range(-spawnRange, spawnRange);
            float spawnPointY = transform.position.y + Random.Range(0,heightRange);
            Vector3 spawnPoint = new Vector3(spawnPointX,spawnPointY,transform.position.z);
            int randomPrefabIndex = Random.Range(0, prefabs.Length);

            float waitTime = Random.Range(minSpawnTime*(5/gameSpeed), maxSpawnTime*(5/gameSpeed));    
            yield return new WaitForSeconds(waitTime);

            Instantiate(prefabs[randomPrefabIndex], spawnPoint, prefabs[randomPrefabIndex].transform.rotation);
        }
    }

    
}
