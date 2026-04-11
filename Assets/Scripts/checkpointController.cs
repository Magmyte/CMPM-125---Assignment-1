using UnityEngine;

public class checkpointController : MonoBehaviour
{
    public checkpointController next;

    public MeshRenderer left;
    public MeshRenderer right;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        vehicleController vehicle = other.gameObject.GetComponent<vehicleController>();
        if (vehicle != null && vehicle.target == this)
        {
            vehicle.target = next;

            next.left.materials[0].color = Color.red;
            next.right.materials[0].color = Color.red;
            left.materials[0].color = Color.white;
            right.materials[0].color = Color.white;

            vehicle.checkpoints++;

            if (vehicle.checkpoints >= 11) {
                vehicle.checkpoints = 0;
                vehicle.laps++;
            }
        }
    }
}
