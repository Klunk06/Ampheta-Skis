using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float gameSpeed = 5f;

    public float maxMoveSpeed = 10f;

    public float currentSpeed = 5f;

    public float currentAngle;

    public float targetAngleMax = 75;

    public float turnSpeed = 5f;
    
    public float movementRange = 8f;
    
    private Rigidbody rb;
    private float horizontalInput;

    public ParticleSystem leftSkiParticles;
    public ParticleSystem rightSkiParticles;
    private ParticleSystem currentParticle;

    private Transform playerModel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentParticle = leftSkiParticles;
        playerModel = transform.GetChild(0);
    }

    // Update is called once per frame
    void Update()
    {
        //left-right input
        horizontalInput = Input.GetAxisRaw("Horizontal"); 
        
        currentAngle = transform.localEulerAngles.y;
        //180 (starting angle) plus the additional angle you're turning to, positive or negative dependant on input
        float targetAngle = 180 + (targetAngleMax*-horizontalInput);
        //Make steps from current angle to target angle 
        float nextAngleMovedTo = Mathf.MoveTowardsAngle(currentAngle,targetAngle,turnSpeed*Time.deltaTime);
        //turn handler using nextAngleMovedTo
        playerModel.localRotation = Quaternion.Euler(0f, nextAngleMovedTo, 0f);

        //If not going straight & particles are off
        if (horizontalInput != 0 && !currentParticle.isPlaying){
            //set particle to left or right depending on input
            if(horizontalInput > 0){currentParticle = leftSkiParticles;}
            else{currentParticle = rightSkiParticles;}
            //play particles 
            currentParticle.Play();
        }
        //if no input, turn off particles.
        else if(horizontalInput == 0){currentParticle.Stop();}
        
    }
    void FixedUpdate(){
        //apply left-right input to movement
        Vector3 newPosition = rb.position + Vector3.right * (horizontalInput * Time.fixedDeltaTime * gameSpeed);
        //clamp movement to movement range (currently 8)
        newPosition.x = Mathf.Clamp(newPosition.x,-movementRange,movementRange);
        newPosition.z = 4;
        //movement handler using newPosition
        rb.MovePosition(newPosition);
    }
}