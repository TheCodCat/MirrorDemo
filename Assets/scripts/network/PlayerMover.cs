using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover : NetworkBehaviour
{
    [SerializeField] private InputActionProperty moveAction;
    [SerializeField] private Vector2 input;
    [SerializeField] private float speed;

    public override void Spawned()
    {
        base.Spawned();
        moveAction.action.Enable();
        moveAction.action.performed += Action_performed;
        moveAction.action.canceled += Action_performed;
    }

    public override void FixedUpdateNetwork()
    {
        transform.Translate(input * speed * Time.deltaTime);
    }
    private void Action_performed(InputAction.CallbackContext obj)
    {
        if (!HasStateAuthority) return;

        input = obj.ReadValue<Vector2>();
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        base.Despawned(runner, hasState);
        moveAction.action.Disable();
        moveAction.action.performed -= Action_performed;
        moveAction.action.canceled -= Action_performed;
    }
}
