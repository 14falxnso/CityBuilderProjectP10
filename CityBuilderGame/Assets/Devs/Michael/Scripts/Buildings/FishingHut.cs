using UnityEngine;

public class FishingHut : BuildingBase
{
    protected override ResourceType ProducedResource => ResourceType.Food;
    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the fishing building when clicked
        Debug.Log("FishingHut clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        // Additional logic specific to the fishing building when placed
        Debug.Log("FishingHut placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the fishing building when moved
        Debug.Log("FishingHut moved!");
    }
    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();
        Tutorialpanel.SetActive(false);
        CurrentOutputText.text = buildingLevel + " fish per 7s";

        if (buildingLevel + 1 > maxBuildingLevel)
        {
            NextOutputText.text = "";
        }
        else
        {
            NextOutputText.text = (buildingLevel + 1) + " fish per 7s";
        }
    }

    public void SwitchToMiniGameScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("FelixVisScenehaha");
    }

}