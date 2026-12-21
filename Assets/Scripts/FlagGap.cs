using UnityEngine;

public class FlagGap : MonoBehaviour
{
    private float flagDistance;

    private float flagRotationInDegrees;

    public GameObject flag;

    private GameObject FlagSpawner;
    private FlagSpawner flagSpawner;

    private GameObject pointFlagsLookAt;
    
    private GameObject GameManager;
    private GameManager gameManager;

    void Start()
    {
        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>();   

        FlagSpawner = GameObject.FindWithTag("FlagSpawner");
        flagSpawner = FlagSpawner.GetComponent<FlagSpawner>();
        
        pointFlagsLookAt = FlagSpawner.transform.GetChild(0).gameObject;
        flagDistance = Random.Range(2.5f,5f);

        
        
        Vector3 leftFlagPosition = new Vector3(-flagDistance + transform.position.x,transform.position.y,transform.position.z);
        Vector3 rightFlagPosition = new Vector3(flagDistance + transform.position.x,transform.position.y,transform.position.z); 

        

        GameObject leftFlag = Instantiate(flag,leftFlagPosition,flag.transform.rotation,transform);
        leftFlag.transform.SetParent(transform, false);
        leftFlag.transform.LookAt(pointFlagsLookAt.transform);
        GameObject rightFlag = Instantiate(flag,rightFlagPosition,flag.transform.rotation,transform);
        rightFlag.transform.SetParent(transform, false);
        rightFlag.transform.LookAt(pointFlagsLookAt.transform);
        AlignFlags(rightFlag,leftFlag);


        BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();

        boxCollider.isTrigger = true;
        boxCollider.center = Vector3.zero;
        boxCollider.size = new Vector3(flagDistance*2 + 2, 4f, 1f);

    }

    // Update is called once per frame
    void Update()
    {
        if(!gameManager.GameOn){Destroy(gameObject);}
    }
    void AlignFlags(GameObject rightFlag, GameObject leftFlag){
        if(transform.position.x < -3){
            leftFlag.transform.rotation = rightFlag.transform.rotation;

        }
        else if(transform.position.x > 3){
            rightFlag.transform.rotation = leftFlag.transform.rotation;

        }
    }
}
