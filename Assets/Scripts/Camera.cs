using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class CameraOrbital : MonoBehaviour
{
    public Transform target;
    public float distance;
    public float sensibility = 50f;

    float pitch, yaw;

    void Start()
    {

    }
    void Update()
    {
        GetInputs();
    }

    private void FixedUpdate()
    {
        RotateIt();
    }

    void GetInputs()
    {
        //yaw += InputSystem.actions.FindAction("Look").ReadValue<Vector2>().x * sensibility * Time.deltaTime;
        yaw = 0;//Mathf.Clamp(yaw,-15,15);
        pitch -= InputSystem.actions.FindAction("Look").ReadValue<Vector2>().y * sensibility * Time.deltaTime;
        pitch = 0;//Mathf.Clamp(pitch,-15,15);

    }

    void RotateIt()
    {
        Vector3 offset = new Vector3(0.5f, 20f, -distance);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = target.position + rotation * offset;
        transform.LookAt(target.position);
    }

}
