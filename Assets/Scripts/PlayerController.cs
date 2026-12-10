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
        //starting angle plus the additional angle you're turning to, positive or negative dependant on input
        float targetAngle = (targetAngleMax*-horizontalInput);
        //Make steps from current angle to target angle 
        float nextAngleMovedTo = Mathf.MoveTowardsAngle(currentAngle,targetAngle,turnSpeed*Time.deltaTime);
        //turn handler using nextAngleMovedTo
        transform.localRotation = Quaternion.Euler(0f, nextAngleMovedTo, 0f);





        /*If not going straight & particles are off
        if (horizontalInput != 0 && !currentParticle.isPlaying){

            //set particle to left or right depending on input and stop other side particle
            if(horizontalInput > 0){
                currentParticle = rightSkiParticles;
                leftSkiParticles.Stop();
            }
            else{
                currentParticle = leftSkiParticles;
                rightSkiParticles.Stop();
            }
            //play particles 
            currentParticle.Play();
        } */

        if (horizontalInput > 0f && transform.rotation.y >= targetAngle)
        {
            if (!rightSkiParticles.isPlaying) rightSkiParticles.Play();
            if (leftSkiParticles.isPlaying) leftSkiParticles.Stop();
        }
        else if (horizontalInput < 0f && transform.rotation.y <= targetAngle)
        {
            if (!leftSkiParticles.isPlaying) leftSkiParticles.Play();
            if (rightSkiParticles.isPlaying) rightSkiParticles.Stop();
        }
        else
        {
            if (rightSkiParticles.isPlaying) rightSkiParticles.Stop();
            if (leftSkiParticles.isPlaying) leftSkiParticles.Stop();
        }
        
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