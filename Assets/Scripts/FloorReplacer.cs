using UnityEngine;

public class FloorReplacer : MonoBehaviour
{
    public GameObject floor;
    public MoveForward moveForward;
    public float floorRadius;

    private GameObject spawnedFloor;

    void Start()
    {
        floorRadius = floor.GetComponent<Renderer>().bounds.size.x / 2;        
    }

    void Update()
    {

    }
}
