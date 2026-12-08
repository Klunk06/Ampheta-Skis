using UnityEngine;

public class FlagGap : MonoBehaviour
{
    private float flagDistance;

    private float flagRotationInDegrees;

    public GameObject flag;

    private GameObject SpawnManager;
    private SpawnManager spawnManager;

    void Start()
    {
        SpawnManager = GameObject.FindWithTag("GameController");
        spawnManager = SpawnManager.GetComponent<SpawnManager>();

        flagDistance = Random.Range(2.5f,5f);

        flagRotationInDegrees = Random.Range(-50,50);
        transform.Rotate(0f,flagRotationInDegrees,0f);
        
        Vector3 leftFlagPosition = new Vector3(-flagDistance + spawnManager.spawnPointX,transform.position.y,transform.position.z);
        Vector3 rightFlagPosition = new Vector3(flagDistance + spawnManager.spawnPointX,transform.position.y,transform.position.z); 

        GameObject leftFlag = Instantiate(flag,leftFlagPosition,flag.transform.rotation,transform);
        leftFlag.transform.SetParent(transform, false);
        GameObject rightFlag = Instantiate(flag,rightFlagPosition,flag.transform.rotation,transform);
        rightFlag.transform.SetParent(transform, false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
