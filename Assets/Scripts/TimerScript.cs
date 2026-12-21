using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float TargetPosition = -0.95f;

    public float speedIncrease;
    
    public GameObject GameManager;
    public GameManager gameManager;

    public GameObject TimerBack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localPosition = new Vector3 (-0.7f,0.95f,-0.82f);
        gameManager = GameManager.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 current = transform.localPosition;
        if(gameManager.GameOn){
            
            current.y = Mathf.MoveTowards(current.y, TargetPosition, (gameManager.gameSpeed)/500 * Time.deltaTime);
            transform.localPosition = current;
        }
        if(current.y <= TargetPosition){
            gameManager.StopGame();
            Destroy(TimerBack);
            Destroy(gameObject);
        }
    }
}
