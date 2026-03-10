using Data.ScriptableObjects;
using UnityEngine;
using UnityEngine.Events;

namespace Systems.Interaction
{
    public class InteractionBehaviour : MonoBehaviour
    {
        public Building buildingData;

        public UnityEvent[] onInteract;
        public UnityEvent[] onDeselect;
    }
}