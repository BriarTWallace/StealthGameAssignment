using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sneakSpeed = 2f;
    public bool toggleSneak = false;

    public KeyCode sneakKey = KeyCode.LeftShift;

    public bool IsSneaking;

    private Rigidbody rb;
    private Vector3 inputDir;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }


    
    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        inputDir = new Vector3(h, 0, v).normalized;

        if (toggleSneak)
        {
            if (Input.GetKeyDown(sneakKey))
                IsSneaking = !IsSneaking;
        }
        else
        {
            IsSneaking = Input.GetKey(sneakKey);
        }
    }

    void FixedUpdate()
    {
        float speed = IsSneaking ? sneakSpeed : walkSpeed;
        Vector3 move = inputDir * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        if (inputDir.sqrMagnitude > 0.001f)
        {
            Quaternion rot = Quaternion.LookRotation(inputDir, Vector3.up);
            rb.MoveRotation(rot);
        }
    }
}
