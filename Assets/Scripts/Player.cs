
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Transform target;
    public Animator ani;
    Vector2 MoveDir;
    Rigidbody Rb;

    int speed = 5;

    void Start()
    {
        Rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Slerp(target.transform.rotation, transform.rotation, speed * Time.deltaTime);
        MoveDir = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();

        if (InputSystem.actions.FindAction("Jump").IsPressed())
        {
            ani.SetBool("HoldingGun",true);
        }
        else
        {
            ani.SetBool("HoldingGun",false);
            
        }
    }

    void FixedUpdate()
    {
        //Rb.linearVelocity = new Vector3(MoveDir.x, 0, MoveDir.y) * speed;
        MoveIt();
    }


    void MoveIt()
    {
        Vector3 input_dir = new Vector3(MoveDir.x, 0, MoveDir.y);
        //camera data
        if (input_dir.magnitude > 0.1f)
        {
            Vector3 target_foward = target.forward;
            Vector3 target_dir = target.right;

            target_foward.y = 0;
            target_dir.y = 0;

            target_foward.Normalize();
            target_dir.Normalize();

            Vector3 move_dir = target_foward * MoveDir.y + target_dir * MoveDir.x;
            move_dir.Normalize();

            Quaternion target_rot = Quaternion.LookRotation(move_dir);
            Quaternion final_rot = Quaternion.Slerp(transform.rotation, target_rot, speed * Time.deltaTime);
            transform.rotation = final_rot;

            Rb.linearVelocity = move_dir * speed;
        }
        else
        {
            Rb.linearVelocity = Vector3.zero;
        }
    }
}
