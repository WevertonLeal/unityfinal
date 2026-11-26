using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class Camera : MonoBehaviour
{
    public Transform target;
    public float distance;
    public float sensibility = 100f;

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
        yaw += InputSystem.actions.FindAction("Look").ReadValue<Vector2>().x * sensibility * Time.deltaTime;
        pitch -= InputSystem.actions.FindAction("Look").ReadValue<Vector2>().y * sensibility * Time.deltaTime;
         pitch = Mathf.Clamp(pitch,-20,20);

    }

    void RotateIt()
    {
        Vector3 offset = new Vector3(0, 0, -distance);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = target.position + rotation * offset;
        transform.LookAt(target.position);
    }

}
