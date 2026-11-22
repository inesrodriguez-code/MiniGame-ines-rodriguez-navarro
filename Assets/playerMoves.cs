using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class playerMoves : MonoBehaviour
{

    public InputActionAsset InputActions;
    public Rigidbody player;
    private float speed = 15f;

    private InputAction moving;
    private Vector3 direction;

    private void Awake()
    {
        moving = InputSystem.actions.FindAction("Move");
    }


    private void FixedUpdate()
    {
        Vector2 moveInput = moving.ReadValue<Vector2>();
        direction = new Vector3(moveInput.x, 0, moveInput.y);

        MovePlayer();
    }

    private void MovePlayer()
    {
        Vector3 moveVector = direction * speed * Time.deltaTime;
        transform.position += moveVector;

    }

}