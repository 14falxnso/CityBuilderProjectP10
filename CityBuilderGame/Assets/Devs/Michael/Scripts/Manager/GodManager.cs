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
        // efficiency van research kosten +20%
    }
    private void FoodMode()
    {
        // efficiency van food storage / building +20%
    }
    private void FertilityMode() 
    {
        // populatie gaat omhoog
        
    }
    private void MaterialGirlMode()
    {
        // efficiency van materialbuilding +20%
    }
}
