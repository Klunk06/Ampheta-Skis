using UnityEngine;
using System.Collections;
public class SpawnTrees : MonoBehaviour
{
    public GameObject Tree;
    public float minSpawnTime = .3f;
    public float maxSpawnTime = 2f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);

            Instantiate(Tree, transform.position, Tree.transform.rotation);
        }
    }

    void Update()
    {
        
    }
}
