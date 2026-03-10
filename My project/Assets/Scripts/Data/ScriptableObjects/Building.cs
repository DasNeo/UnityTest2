using Systems.CityGeneration;
using Systems.Interaction.Interfaces;
using UnityEngine;

namespace Data.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Building", menuName = "Scriptable Objects/Building")]
    public class Building : ScriptableObject
    {
        public GameObject prefab;
        public int weight = 0;
        public string title;
        public BuildingGenerator.BuildingType buildingType;

        public int hp;
    }
}
