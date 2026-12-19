using UnityEngine;
using UnityEngine.InputSystem;
using Utils;

namespace Input
{
    public class GameInputHandler : MonoBehaviour
    {
        private InputSystem_Actions actions;
        
        
        private void Awake()
        {
            actions = new InputSystem_Actions();
            actions.Enable();
            actions.Game.Click.performed += OnClick;
        }

        private void OnClick(InputAction.CallbackContext obj)
        {
            Collider2D hit = Physics2D.OverlapPoint(Camera.main!.ScreenToWorldPoint(actions.Game.MousePosition.ReadValue<Vector2>()));

            if (!hit) return;
            
            IInteractable interactable = hit.GetComponent<IInteractable>();
            interactable?.Interact();
        }
    }
}