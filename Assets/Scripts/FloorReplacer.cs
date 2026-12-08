using UnityEngine;

public class FloorReplacer : MonoBehaviour
{
    public GameObject floor;
    public MoveForward moveForward;
    public float floorRadius;

    private GameObject spawnedFloor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        floorRadius = floor.GetComponent<Renderer>().bounds.size.x / 2;        
    }

    // Update is called once per frame
    void Update()
    {

    }
}
