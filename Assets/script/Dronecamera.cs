using UnityEngine;
using UnityEngine.InputSystem;

public class Dronecamera : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Vector2 moveInput;

    void Update()
    {
        
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed * Time.deltaTime;
        transform.Translate(movement);
    }

    
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public Boxelblock GetBoxelblockAt(Vector3 worldPosition)
    {
        return null;
    }
}