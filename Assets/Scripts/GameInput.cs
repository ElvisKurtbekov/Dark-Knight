using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    private PlayerInput _playerInput;

    public event EventHandler OnPlayerAttack;
    public event EventHandler OnPlayerDash;

    private void Awake()
    {
        Instance = this;
        _playerInput = new PlayerInput();
        gameObject.AddComponent<GameMenu>();
        gameObject.AddComponent<ForestScore>();

        _playerInput.Combat.Attack.started += PlayerAttack_started;
        _playerInput.Player.Dash.performed += PlayerDash_performed;
    }

    public void EnableGameplay()
    {
        _playerInput.Enable();
    }

    private void OnDestroy()
    {
        _playerInput.Combat.Attack.started -= PlayerAttack_started;
        _playerInput.Player.Dash.performed -= PlayerDash_performed;
        _playerInput.Disable();
        _playerInput.Dispose();
    }

    private void PlayerDash_performed(InputAction.CallbackContext obj)
    {
        OnPlayerDash?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = _playerInput.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }

    public Vector2 GetMousePosition()
    {
        Vector2 mousePos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
        return mousePos;

    }

    public void DisableMovement()
    {
        _playerInput.Disable();
    }

    private void PlayerAttack_started(InputAction.CallbackContext obj)
    {
        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }
}