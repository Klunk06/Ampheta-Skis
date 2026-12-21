using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool GameOn = false; 

    public float gameSpeed = 5f;
    private SpawnManager[] spawnManagerList;

    public GameObject FlagSpawner;
    public FlagSpawner flagSpawner;

    public GameObject playerModel;
    public GameObject playerFallenModel;

    public GameObject player;
    public PlayerController playerController;

    public int MethScore = 0;

    public TextMeshProUGUI MethScoreText;
    
    public GameObject EndGamePanel;
    public TextMeshProUGUI EndTextBox; 

    public int FlagMultiplier = 1;

    public Volume vignetteVolume; 

    public MusicHandler musicHandler;
    public AudioClip MethSong;

    public GameObject Star;

    public MultiplierScript multiplierScript;

    public GameObject startPanel;

    public float StartTime;
    public float EndTime;
    public float timeElapsed;

    public int HighestMultiplier;

    void Start()
    {
        StopGame();
        ResetFlagMultiplier();
        startPanel.SetActive(true);
        MethScoreText.gameObject.SetActive(false);
        flagSpawner = FlagSpawner.GetComponent<FlagSpawner>();

        spawnManagerList = FindObjectsByType<SpawnManager>(FindObjectsSortMode.None);

        player = GameObject.FindWithTag("Player"); 
        playerController = player.GetComponent<PlayerController>();

        EndGamePanel.SetActive(false);
        Star.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
     if(Input.GetKeyDown(KeyCode.Space)&&!GameOn){
        StartGame();
     }
    }

    public void StartGame(){
        startPanel.SetActive(false);
        gameSpeed = 5;
        GameOn = true;
        StartTime = Time.time;
        foreach (SpawnManager script in spawnManagerList){
            script.StartSpawnRoutine();
            }
        flagSpawner.StartFlagCoroutine();
        
    }
    public void StopGame(){
        gameSpeed = 0; 
        GameOn = false;

        if(MethScore > 3){
            playerModel.SetActive(false);
            playerFallenModel.SetActive(true);
        }
        EndTime = Time.time;
        timeElapsed = EndTime - StartTime;
        GenerateEndText();
    }

    public void RestartGame(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddMethPoint(){
        MethScore++;
        MethScoreText.gameObject.SetActive(true);
        MethScoreText.text = "Drugs Taken: "+MethScore;
        UpdateGameSpeed();
        if(MethScore == 5){musicHandler.SwitchTrack(MethSong);}
    }
    public int GetMethScore(){return MethScore;}


    public void IncreaseFlagMultiplier(){
        FlagMultiplier++;
        multiplierScript.UpdateMultiplierText();
        UpdateGameSpeed();
        if(FlagMultiplier > HighestMultiplier){
            HighestMultiplier = FlagMultiplier;
        }
    }

    public void ResetFlagMultiplier(){
        FlagMultiplier = 1;
        multiplierScript.DisableMultiplier();
        UpdateGameSpeed();
    }

    public void UpdateGameSpeed(){
        gameSpeed = (5 + MethScore*5) + FlagMultiplier;

    }

    void GenerateEndText(){
        string EndText = "";
        EndGamePanel.SetActive(true);
        if(MethScore >= 5){
            EndText = "\"Slippery Slope\"\n";
        }
        else if(MethScore > 0 && MethScore < 5){
            EndText = "\"Almost a Clean Win\"\n";
        }
        else{
            EndText = "\"D.A.R.E Student\"\nDrugs are bad!\nTake this star as a gift\n for daring to not do drugs";
            Star.SetActive(true);
        }
        string MaxComboString = "\n\nHighest Flag Combo: "+HighestMultiplier;
        float roundedElapsedTime = Mathf.Round(timeElapsed * 100f) / 100f;
        string ElapsedTimeString = "\nYour Time: "+roundedElapsedTime+" Seconds";
        EndTextBox.text = "You got the Ending:\n"+EndText+MaxComboString+ElapsedTimeString;
    }   

}