using System;
using System.Collections.Generic;
using System.Linq;
using Core.Interfaces;
using Data.ScriptableObjects;
using Models;
using NUnit.Framework;
using Systems.Interaction;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using Random = UnityEngine.Random;

namespace Systems.CityGeneration
{
    public class BuildingGenerator : MonoBehaviour
    {
        [Inject] private IGameSettingsService _gameSettingsService;
        [Inject] private ICameraService _cameraService;

        public Grid grid;
        public Building[] buildingPrefabs;
        public Building homeBasePrefab;
        public GameObject container;

        private readonly List<(Building, Vector2)> _buildings = new();

        public enum BuildingType
        {
            Building,
            BuildingGreen,
            BuildingRed,
            HomeBase
        }

        public (Building, Vector2) HomeBase
        {
            get
            {
                var building = _buildings
                    .FirstOrDefault(r => r.Item1.buildingType == BuildingType.HomeBase);
                if (building.Item1 is null)
                    return default;
                return new ValueTuple<Building, Vector2>(building.Item1,
                    new Vector2(building.Item2.x + 1, building.Item2.y + 1.5f));
            }
        } 
        
        private void Start()
        {
            InitializeGrid();
            _cameraService.SetCameraPosition(HomeBase.Item2);
        }

        private void InitializeGrid()
        {
            var maxX = _gameSettingsService.Settings.MapSizeX;
            var maxY = _gameSettingsService.Settings.MapSizeY;
            
            InitializeHomeBase(maxX, maxY);
            
            for (int x = 0; x < maxX; x++)
            {
                for (int y = 0; y < maxY; y++)
                {
                    if(_buildings.Count(r => 
                           r.Item2.x == x &&
                           r.Item2.y == y) > 0)
                        continue;
                    
                    Vector3Int cell = new Vector3Int(x, y, 0);
                    Vector3 position = grid.GetCellCenterWorld(cell);
                    
                    var go = Instantiate(GetRandomBuilding(out var type), position, Quaternion.identity);
                    go.transform.SetParent(container.transform);
                    var behaviour = go.GetComponent<InteractionBehaviour>();
                    behaviour.buildingData = type;
                    _buildings.Add((type, position));
                }
            }
        }

        private void InitializeHomeBase(int maxX, int maxY)
        {
            int centerX = maxX / 2 - 1;
            int centerY = maxY / 2 - 1;

            Vector3 pos1 = grid.GetCellCenterWorld(new Vector3Int(centerX, centerY, 0));
            Vector3 pos2 = grid.GetCellCenterWorld(new Vector3Int(centerX + 1, centerY + 1, 0));

            Vector3 centerPos = (pos1 + pos2) / 2f;
            var go = Instantiate(homeBasePrefab.prefab, centerPos, Quaternion.identity);
            go.transform.SetParent(container.transform);
            var behaviour = go.AddComponent<InteractionBehaviour>();
            behaviour.buildingData = homeBasePrefab;
            
            _buildings.Add((homeBasePrefab, new Vector2(centerX, centerY)));
            _buildings.Add((homeBasePrefab, new Vector2(centerX + 1, centerY)));
            _buildings.Add((homeBasePrefab, new Vector2(centerX, centerY + 1)));
            _buildings.Add((homeBasePrefab, new Vector2(centerX + 1, centerY + 1)));
        }
        
        private GameObject GetRandomBuilding(out Building type)
        {
            int totalWeight = 0;

            foreach (var b in buildingPrefabs)
                totalWeight += b.weight;

            int random = Random.Range(0, totalWeight);

            foreach (var b in buildingPrefabs)
            {
                if (random < b.weight)
                {
                    type = b;
                    return b.prefab;
                }

                random -= b.weight;
            }
            type = buildingPrefabs[0];
            return type.prefab;
        }
    }
}