using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody myRigidbody;
    [SerializeField] private float Accelaration = 5f;
    [SerializeField] InputAction Accelarate;
    [SerializeField] InputAction Rotate;
    [SerializeField] private float RotateSpeed;
 
    private void OnEnable()
    {
        Accelarate.Enable();
        Rotate.Enable();
    } 
    
    void Start()
    {

        myRigidbody = GetComponent<Rigidbody>();
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Flying();
        Rotating();
    }

    private void Flying()
    {
        if (Accelarate.IsPressed())
        {
            myRigidbody.AddRelativeForce(Vector3.up * Accelaration * Time.deltaTime);
            Debug.Log("Accelerating");
        }
    }


    private void Rotating()
    {
        float rotationInput = Rotate.ReadValue<float>();
        transform.Rotate(Vector3.forward * rotationInput * RotateSpeed * Time.deltaTime);
        Debug.Log("Rotating");
    }
}
