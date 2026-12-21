using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 5f;
    
    private GameObject GameManager;
    private GameManager gameManager;

    public float despawnPoint = 110;


    void Start()
    {
        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>();       
    }

    // Update is called once per frame
    void Update()
    {
        speed = gameManager.gameSpeed;
        if(gameManager.GameOn){
        transform.Translate(Vector3.forward * speed * Time.deltaTime,Space.World);
        }
        if(transform.position.z >= despawnPoint){
            Destroy(gameObject);
        }
    }

}
