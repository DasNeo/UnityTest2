using Core.Interfaces;
using Systems.CityGeneration;
using Systems.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Core.Services
{
    public class InteractionService : IInteractionService
    {
        [Inject] public Camera Camera;
        
        public static event System.Action<InteractionBehaviour> OnClick;

        public InteractionService(PlayerInputActions playerInputActions)
        {
            playerInputActions.Interaction.LeftClick.performed += LeftClickOnperformed;
        }

        private void LeftClickOnperformed(InputAction.CallbackContext obj)
        {
            Vector2 worldPos = Mouse.current.position.ReadValue();
            Vector3 worldPoint = Camera.ScreenToWorldPoint(worldPos);
            worldPoint.z = 0;
            
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

            if (hit.collider != null)
            {
                GameObject clickedObject = hit.collider.gameObject;
                Debug.Log("Clicked object: " + clickedObject.name);
                
                var interactionBehaviour = clickedObject.GetComponent<InteractionBehaviour>();
                if (interactionBehaviour != null)
                {
                    var scriptableObject = interactionBehaviour.buildingData;
                    Debug.Log("Building data: " + scriptableObject.title);
                }
                OnClick?.Invoke(interactionBehaviour);
            }
        }
    }
}