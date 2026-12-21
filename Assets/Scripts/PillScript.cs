using UnityEngine;

public class PillScript : MonoBehaviour
{
    public float bounceHeight = .5f;
    public float bounceSpeed = 2f;
    public float spinSpeed = 20f;

    public Vector3 startPos;

    private GameObject GameManager;
    private GameManager gameManager;

    private int MethScore;

    void Start()
    {
        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>();   
        
        startPos = transform.position;
        MethScore = gameManager.GetMethScore();
        float randomStartRotation = Random.Range(0,360);
        transform.Rotate(0f,randomStartRotation,0f,Space.Self);
        if(MethScore >= 3){
            transform.localScale = new Vector3(gameManager.MethScore*0.33f,gameManager.MethScore*0.33f,gameManager.MethScore*0.33f);
            transform.position = new Vector3(transform.position.x,transform.position.y+MethScore,transform.position.z);
            }

    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;

        if(MethScore >= 3){
            newY = newY/MethScore;
        }
       
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
    

        if(!gameManager.GameOn){Destroy(gameObject);}

    }
}

