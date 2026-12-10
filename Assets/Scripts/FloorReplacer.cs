using UnityEngine;

public class FloorReplacer : MonoBehaviour
{
    public float scrollSpeedY = 0.2f;
    
    private Renderer rend;

    private GameObject player;
    private PlayerController playerController;

    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();

        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        scrollSpeedY = 0.02f * playerController.gameSpeed;
        float offsetY = Time.time * scrollSpeedY;
        
        // For URP/HDRP, change "_MainTex" to "_BaseMap" if needed
        rend.material.mainTextureOffset = new Vector2(0, offsetY);
    }
}
