using UnityEngine;

public abstract class BuildingBase : MonoBehaviour
{
    public int TimeBetweenActivations = 10;
    private int currentTimer = 1;

    [Header("UI Info")]
    public GameObject statisticsUI;
    public GameObject bigTabUI;
    public GameObject upgradeButton;

    [Range(1, 150)] // 100 is normaal, 150 is ff als max
    public int currentEfficiency = 50;

    public int buildingLevel = 1;


    virtual public void OnBuildingClicked()
    {
        Debug.Log("Building clicked: " + gameObject.name);

    }

    virtual public void OnBuildingPlaced()
    {
        //Audio effect ofzo?
        //Koele animatie ofzo idk?
    }

    virtual public void OnBuildingMoved()
    {
        //Audio effect ofzo?
        //Koele animatie ofzo idk?
    }

    virtual public void BuildingUse()
    {
        //Reepat the benefits of the building, like catching fih or something
        //Sounds, animations, etc
    }

    virtual public void OnBuildingUpgraded()
    {
        //Upgrade the building, make it more efficient, etc
        //Sounds, animations, etc
    }

}




