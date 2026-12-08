using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 5f;
    private GameObject player;
    private PlayerController playerController;

    public float despawnPoint = 110;


    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        speed = playerController.gameSpeed;
        transform.Translate(Vector3.forward * speed * Time.deltaTime,Space.World);

        if(transform.position.z >= despawnPoint){
            Destroy(gameObject);
        }
    }

}
