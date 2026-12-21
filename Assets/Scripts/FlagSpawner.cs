using UnityEngine;
using System.Collections;

public class FlagSpawner : MonoBehaviour
{
    public float spawnRange = 12f;

    public float minSpawnTime = .3f;
    public float maxSpawnTime = 2f;

    public GameObject redFlag;
    public GameObject blueFlag;

    private GameObject GameManager;
    private GameManager gameManager;

    private bool IsRed = true;


    public float spawnPointX;

    void Start()
    {

        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>();       
    
    }
    public void StartFlagCoroutine(){
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine(){
        while(gameManager.GameOn){
            float waitTimeModifier = (gameManager.MethScore > 0) ? gameManager.gameSpeed/(5*gameManager.MethScore) : gameManager.gameSpeed/5;
            float waitTime = Random.Range(minSpawnTime/(waitTimeModifier), maxSpawnTime/(waitTimeModifier));

            spawnPointX = transform.position.x + Random.Range(-spawnRange, spawnRange);
            Vector3 spawnPoint = new Vector3(spawnPointX,transform.position.y,transform.position.z);

            GameObject currentFlag;
            currentFlag = (IsRed) ? redFlag : blueFlag;
            IsRed = !IsRed;
            yield return new WaitForSeconds(waitTime);
            Instantiate(currentFlag, spawnPoint, currentFlag.transform.rotation);

        }

    }

    void Update()
    {

    }
}
