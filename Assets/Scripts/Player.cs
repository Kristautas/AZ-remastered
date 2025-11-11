using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 3.5f;
    public float rotationSpeed = 3.5f;
    [SerializeField] private float rotation;
    [SerializeField] private float forwardInput;
    

    void Update()
    {
        forwardInput = Input.GetAxisRaw("Vertical");
        rotation = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
            
            // rb.linearVelocity = new Vector2(forwardInput * rb.rotation, forwardInput * moveSpeed);

            // TODO Rotation
            rb.angularVelocity = -rotation * rotationSpeed;
            // rb.angularVelocity = rb.rotation + rotation * rotationSpeed;
            // transform.Rotate(Vector3.forward * (-rotation * Time.deltaTime * rotationSpeed));
            // transform.up(Vector3.up * (forwardInput * moveSpeed));

            //TODO Moving
            float currentSpeed = forwardInput < 0 ? moveSpeed * 0.5f : moveSpeed;
            
            // transform.Translate(Vector3.up * (forwardInput * speed/100));
            Vector2 move = transform.up * (forwardInput * moveSpeed);

            rb.linearVelocity = move;



            //     forwardInput = Input.GetAxisRaw("Vertical");
            //     
            //     float speed;
            //     if (forwardInput < 0) speed = moveSpeed / 2;
            //     else speed = moveSpeed;
            //     // transform.Translate(Vector3.up * (forwardInput * speed/100));
            //     Vector2 move = transform.up * (forwardInput * speed * Time.fixedDeltaTime);
            //     rb.MovePosition(rb.position + move);
    }
}
