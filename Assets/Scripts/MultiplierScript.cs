using UnityEngine;
using TMPro;

public class MultiplierScript : MonoBehaviour
{

    public GameObject player;
    public PlayerController playerController;

    public TextMeshProUGUI multiplierText;

    void Start()
    {
        player = GameObject.FindWithTag("Player"); 
        playerController = player.GetComponent<PlayerController>();

        multiplierText = GetComponent<TextMeshProUGUI>(); 
    }

    void Update()
    {
        UpdateMultiplierText();
    }

    public void DisableMultiplier(){
        multiplierText.gameObject.SetActive(false);
    }
    public void UpdateMultiplierText(){
        
        multiplierText.gameObject.SetActive(true);
        multiplierText.text = playerController.FlagMultiplier+"x";
    }
}
