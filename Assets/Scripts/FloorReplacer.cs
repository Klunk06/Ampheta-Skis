using UnityEngine;

public class FloorReplacer : MonoBehaviour
{    
    private Renderer rend;

    private GameObject GameManager;
    private GameManager gameManager;

    void Start()
    {
        GameManager = GameObject.FindWithTag("GameController"); 
        gameManager = GameManager.GetComponent<GameManager>();   

        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        float offsetY  = 0.02f * gameManager.gameSpeed * Time.time;
        if(gameManager.GameOn){rend.material.mainTextureOffset = new Vector2(0, offsetY);}
    }
}
