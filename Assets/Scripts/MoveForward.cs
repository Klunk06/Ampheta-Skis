using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 5f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime,Space.World);

        if(transform.position.z >= 70){
            Destroy(gameObject);
        }
    }

}
