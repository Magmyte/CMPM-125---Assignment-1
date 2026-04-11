using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class vehicleController : MonoBehaviour
{
    //variables
    public float desired_acceleration;
    public float impulse;
    public float turnrate;

    public checkpointController target;

    public TextMeshProUGUI timelbl;
    public float startTime;

    public TextMeshProUGUI checkpointNum;
    public int checkpoints;

    public TextMeshProUGUI lapsNum;
    public int laps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // set the first checkpoint's poles to red color
        target.left.materials[0].color = Color.red;
        target.right.materials[0].color = Color.red;

        // assigning time
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<Rigidbody>().AddRelativeForce(desired_acceleration * impulse, 0, 0);

        float dx = (Mouse.current.position.x.value - Screen.width / 2) / turnrate;

        if (Mathf.Abs(dx) > 0.01f)
        {
            transform.Rotate(0, dx, 0);
        }

        timelbl.text = string.Format("Current time: {0:F2} seconds", (Time.time - startTime));

        checkpointNum.text = string.Format("Checkpoints: {0}/11", checkpoints);

        lapsNum.text = string.Format("Laps: {0}", laps);
    }

    void OnMove(InputValue action)
    {
        var movement = action.Get<Vector2>();
        desired_acceleration = movement.y;
    }
}
