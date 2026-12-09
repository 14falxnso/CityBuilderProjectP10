using TMPro;
using UnityEngine;

public class GodManager : MonoBehaviour
{
    private CityStatsManager cityManager;
    private PlacedBuildingList placedBuildingList;
    // link aan buildingManager? -> kan zien welke gebouwen je hebt

    private float multiplier;
    private void Start()
    {
        placedBuildingList = GetComponent<PlacedBuildingList>();
        cityManager = GetComponent<CityStatsManager>();
    }

    private string[] godModes = // time to go godmode
    {
        "Sea", "Wisdom" , "Food", "Fertility" , "Material girl"
    };

    private void SeaMode()
    {
        // door lopen door de cleaningBuilding en elke checken, daarvan de currenteffiency naar 1.2f;
        for (int i = 0; i < placedBuildingList.cleaningHuts.Count; i++) 
        {
            CleaningBuilding cleaningBuilding = placedBuildingList.cleaningHuts[i];
            cleaningBuilding.currentEfficiency = 120;
        }

        // efficiency van cleaningbuilding +20%
    }
    private void WisdomMode()
    {
        ResearchHut researchHut = placedBuildingList.researchHut;
        researchHut.currentEfficiency = 80;

        // efficiency van research kosten +20% - kosten zijn lager met 20%
    }
    private void FoodMode()
    {
        for (int i = 0; i < placedBuildingList.fishingHuts.Count; i++)
        {
            FishingHut fishingHut = placedBuildingList.fishingHuts[i];
            fishingHut.currentEfficiency = 120; 

            fishingHut = null;
        }

        // efficiency van food storage / building +20%
    }
    private void FertilityMode() 
    {
        for (int i = 0; i < placedBuildingList.residentHouses.Count; i++)
        {
            ResidentHouse residentBuilding = placedBuildingList.residentHouses[i];
            residentBuilding.currentEfficiency = 120;


            if (residentBuilding.buildingLevel == 4)
            {
                residentBuilding.population = 28; // 24
            }
            else if (residentBuilding.buildingLevel == 3)
            {
                residentBuilding.population = 17; // 14
            }
            else if (residentBuilding.buildingLevel == 2)
            {
                residentBuilding.population = 10; // 8
            }
            else if (residentBuilding.buildingLevel == 1)
            {
                residentBuilding.population = 5; // 4
            }

            residentBuilding = null;
        }
        // populatie gaat extra

    }
    private void MaterialGirlMode()
    {
        for (int i = 0; i < placedBuildingList.trawlingNets.Count; i++)
        {
            // efficiency van materialbuilding +20%
            TrawlingNet trawlingNet = placedBuildingList.trawlingNets[i];
            trawlingNet.currentEfficiency = 120;
            trawlingNet = null;
        }
    }
}
