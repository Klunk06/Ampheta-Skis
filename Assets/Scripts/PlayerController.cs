using UnityEngine;
using System;
public class PlayerController : MonoBehaviour
{
    public float speed;

    public float currentAngle;
    public float SpeedOnAngle;

    public float targetAngleMax = 75;

    public float turnSpeed = 5f;
    
    public float movementRange = 8f;
    
    private Rigidbody rb;
    private float horizontalInput;

    public ParticleSystem leftSkiParticles;
    public ParticleSystem rightSkiParticles;
    private ParticleSystem currentParticle;

    private Transform playerModel;

    public GameObject GameManager;
    public GameManager gameManager;


    public bool LastFlagRed = false;
    public int FlagMultiplier;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentParticle = leftSkiParticles;
        playerModel = transform.GetChild(0);

        gameManager = GameManager.GetComponent<GameManager>();

    }

    // Update is called once per frame
    void Update()
    {
        //left-right input
        speed = gameManager.gameSpeed;
        FlagMultiplier = gameManager.FlagMultiplier;
        horizontalInput = Input.GetAxisRaw("Horizontal"); 
        
        currentAngle = transform.localEulerAngles.y;
        //starting angle plus the additional angle you're turning to, positive or negative dependant on input
        float targetAngle;
        if(horizontalInput != 0 && gameManager.GameOn){
            targetAngle = (targetAngleMax * -horizontalInput);
        }
        else{targetAngle = 0;}
        SpeedOnAngle = Math.Abs(targetAngle)/50;
        //Make steps from current angle to target angle 
        float nextAngleMovedTo = Mathf.MoveTowardsAngle(currentAngle,targetAngle,turnSpeed*Time.deltaTime);
        //turn handler using nextAngleMovedTo
        transform.localRotation = Quaternion.Euler(0f, nextAngleMovedTo, 0f);

        if (horizontalInput > 0f && transform.rotation.y >= targetAngle){
            if (!rightSkiParticles.isPlaying && gameManager.GameOn) rightSkiParticles.Play();
            if (leftSkiParticles.isPlaying) leftSkiParticles.Stop();
        }
        else if (horizontalInput < 0f && transform.rotation.y <= targetAngle){
            if (!leftSkiParticles.isPlaying && gameManager.GameOn) leftSkiParticles.Play();
            if (rightSkiParticles.isPlaying) rightSkiParticles.Stop();
        }
        else{
            if (rightSkiParticles.isPlaying) rightSkiParticles.Stop();
            if (leftSkiParticles.isPlaying) leftSkiParticles.Stop();
        }
        
    }
    void FixedUpdate(){
        //apply left-right input to movement
        Vector3 newPosition = rb.position + Vector3.right * (horizontalInput * Time.fixedDeltaTime * speed * (SpeedOnAngle));
        //clamp movement to movement range (currently 8)
        newPosition.x = Mathf.Clamp(newPosition.x,-movementRange,movementRange);
        newPosition.z = 4;
        //movement handler using newPosition
        rb.MovePosition(newPosition);
    }

    void OnTriggerEnter(Collider other){
        if(FlagMultiplier == 1){
                if(other.gameObject.name == "Red Flag Pair(Clone)"){LastFlagRed = false;}
                else if(other.gameObject.name == "Blue Flag Pair(Clone)"){LastFlagRed = true;}
        }
        if(other.gameObject.name == "Red Flag Pair(Clone)"){
            if(!LastFlagRed){
                gameManager.IncreaseFlagMultiplier();
                gameManager.multiplierScript.multiplierText.color = Color.blue;
            }
            else if(LastFlagRed){gameManager.ResetFlagMultiplier();}

            LastFlagRed = !LastFlagRed;
            }
        else if(other.gameObject.name == "Blue Flag Pair(Clone)"){
            if(LastFlagRed){
                gameManager.IncreaseFlagMultiplier();
                gameManager.multiplierScript.multiplierText.color = Color.red;
            }
            else if(!LastFlagRed){gameManager.ResetFlagMultiplier();}

            LastFlagRed = !LastFlagRed;
            }
        else if(other.gameObject.name == "Pills(Clone)"){
            gameManager.AddMethPoint();
            Destroy(other.gameObject);
        }
        else if(other.gameObject.name == "Bear(Clone)"){
            gameManager.ResetFlagMultiplier();
        }
    }
}