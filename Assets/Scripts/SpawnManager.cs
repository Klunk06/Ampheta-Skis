using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public float spawnRange = 8f;
    public GameObject[] prefabs;
    private IEnumerator spawnRoutine;
        
    void Start()
    {
        spawnRoutine = SpawnObj();
        StartCoroutine(spawnRoutine);

    }

    void Update()
    {


    }
    private IEnumerator SpawnObj() {
        float spawnPointX = Random.Range(-spawnRange, spawnRange);
        Vector3 spawnPoint = new Vector3(spawnPointX,transform.position.y,transform.position.z);
        int randomPrefabIndex = Random.Range(0, prefabs.Length);

        Instantiate(prefabs[randomPrefabIndex],spawnPoint,transform.rotation);
        yield return new WaitForSeconds(2f);


    }

}
