using UnityEngine;

public class BearScript : MonoBehaviour
{
    public float speed = 5f;

    private GameObject GameManager;
    private GameManager gameManager;

    public bool randomBool;
    private int leftOrRight;
    public Vector3 spawnPoint;
    void Start()
    {
        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>(); 


        randomBool = Random.value > 0.5f; 
        leftOrRight =(randomBool)?1:-1;
        if(randomBool) transform.Rotate(0f, 180f, 0f);
        spawnPoint = new Vector3(transform.position.x * -leftOrRight,transform.position.y,transform.position.z);
        transform.position = spawnPoint;
    }

    // Update is called once per frame
    void Update()
    {
        speed = gameManager.gameSpeed;
        transform.Translate(Vector3.left * leftOrRight * speed * Time.deltaTime,Space.World);
        if(!gameManager.GameOn){Destroy(gameObject);}
    }

}

