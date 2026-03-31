using UnityEngine;

public class Jump : MonoBehaviour
{
    public float jumpHeight = 3.0f;
    public float gravity = -9.8f;

    private CharacterController _charController;
    private float playerVelocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _charController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        //If space bar is pressed, only jump is player is also grounded
        if (Input.GetKey(KeyCode.Space) && _charController.isGrounded)
        {
            JumpAction();
        }
        ApplyGravity();
        
    }

    private void ApplyGravity()
    {
        if (_charController.isGrounded && playerVelocity < 0.0f)
        {
            playerVelocity = 0.0f;
        } else
        {
            playerVelocity += gravity * Time.deltaTime;
        }
        Vector3 movement = new Vector3(0, playerVelocity * Time.deltaTime, 0);
        _charController.Move(movement);
    }
    private void JumpAction()
    {
        playerVelocity += jumpHeight;
    }
}
