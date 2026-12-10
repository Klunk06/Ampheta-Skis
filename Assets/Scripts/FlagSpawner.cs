using UnityEngine;
using System.Collections;

public class FlagSpawner : MonoBehaviour
{
    public float spawnRange = 8f;

    private GameObject player;
    private PlayerController playerController;

    public float minSpawnTime = .3f;
    public float maxSpawnTime = 2f;

    public GameObject redFlag;
    public GameObject blueFlag;

    private bool IsRed = true;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        StartCoroutine(SpawnRoutine());
    
    }

    IEnumerator SpawnRoutine(){
        while(true){
            float waitTime = Random.Range(minSpawnTime*(5/playerController.gameSpeed), maxSpawnTime*(5/playerController.gameSpeed));

            float spawnPointX = transform.position.x + Random.Range(-spawnRange, spawnRange);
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
        spawnRange = playerController.movementRange;
    }
}
