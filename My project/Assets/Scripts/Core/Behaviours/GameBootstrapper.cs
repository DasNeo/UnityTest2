using System;
using Core.Interfaces;
using Unity.VisualScripting;
using UnityEngine;
using VContainer;

namespace Core.Behaviours
{
    public class GameBootstrapper : MonoBehaviour
    {
        [Inject] public PlayerInputActions PlayerInputActions;

        private void Start()
        {
            PlayerInputActions.Interaction.Enable();
        }
    }
}
