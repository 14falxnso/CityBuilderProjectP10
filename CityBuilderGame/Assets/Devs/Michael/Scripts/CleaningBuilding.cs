using UnityEngine;

public class CleaningBuilding : BuildingBase
{
    private float countTime;

    [SerializeField] private GameObject buildingUI;
    private void Update()
    {
        countTime += Time.deltaTime;
        if (countTime >= 5 )
        {
            currentEfficiency -= 1;
            if (currentEfficiency < 0)
            {
                currentEfficiency = 0;
            }
        }
    }
    public override void BuildingUse()
    {
        // Implement the specific logic for the cleaning building's use
        Debug.Log("Cleaning building is being used!");
        // Add cleaning logic here, such as cleaning in radius
    }

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
        buildingUI.SetActive(true);
        Debug.Log("Cleaning building clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        // Additional logic specific to the fishing building when placed
        Debug.Log("Cleaning building placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the cleaning building when moved
        Debug.Log("Cleaning building moved!");
    }

    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();
        // Additional logic specific to the cleaning building when upgraded
        base.buildingLevel++;
        if(base.buildingLevel == 3)
        {
            currentEfficiency = 100;
        }else if (base.buildingLevel == 2)
        {
            currentEfficiency = 50;
        }
            Debug.Log("Cleaning building upgraded!");
    }

    private void CleanArea()
    {
        // als effiency - level 3 - op level schoonmaken enz

        // op radius maken , hoe hoger het level hoe groter de radius om schoonmaken
    }
}
