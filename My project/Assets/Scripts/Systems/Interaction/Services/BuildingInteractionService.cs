using Core.Services;
using Systems.CityGeneration;
using Systems.Interaction.Interfaces;
using UnityEngine;

namespace Systems.Interaction.Services
{
    public class BuildingInteractionService : IBuildingInteractionService
    {
        private InteractionBehaviour _selectedBuilding;
        private readonly BuildingGenerator _buildingGenerator;
        
        public BuildingInteractionService(BuildingGenerator buildingGenerator)
        {
            _buildingGenerator = buildingGenerator;
            InteractionService.OnClick += InteractionServiceOnOnClick;
        }

        private void InteractionServiceOnOnClick(InteractionBehaviour interaction)
        {
            if(!CanSelectBuilding(interaction))
                return;
            if (_selectedBuilding is not null)
            {
                if (_selectedBuilding == interaction)
                {
                    return;
                }
                foreach (var item in _selectedBuilding.onDeselect)
                {
                    item.Invoke();
                }
            }
            
            _selectedBuilding = interaction;
            if (!(interaction.onInteract?.Length > 0)) 
                return;
            
            foreach (var unityEvent in interaction.onInteract)
            {
                unityEvent.Invoke();
            }
        }
        
        private bool CanSelectBuilding(InteractionBehaviour interaction)
        {
            // Can only select a building if it borders the homebase
            var homeBase = _buildingGenerator.HomeBase;
            var distance = Vector2.Distance(interaction.transform.position, homeBase.Item2);
            return !(distance > 2f);
        }
    }
}