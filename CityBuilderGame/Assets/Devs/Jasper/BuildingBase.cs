using System.Collections;
using UnityEngine;

public abstract class BuildingBase : MonoBehaviour
{
    public int TimeBetweenActivations = 10;
    private int currentTimer = 0;

    [Header("UI Info")]
    public GameObject statisticsUI;
    public GameObject bigTabUI;
    public GameObject upgradeButton;

    [Range(0, 150)] // 100 is normaal, 150 is ff als max
    public int currentEfficiency = 0;

    public int buildingLevel = 1;
    private void Start()
    {
        StartCoroutine(DelayAction());
    }

    virtual public void OnBuildingClicked()
    {
        //Open the building/upgrade menu
        //Highlight the building in some way
        //Be able to see effieciency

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

    public void OpenBuildingDetailTab()
    {
        if (statisticsUI.activeSelf)
        {
            bigTabUI.SetActive(!statisticsUI.activeSelf);
        }
        else
        {
            bigTabUI.SetActive(false);
            statisticsUI.SetActive(true);
        }
    }

    IEnumerator DelayAction()
    {
        while (true)
        {
            BuildingUse();
            yield return new WaitForSeconds(TimeBetweenActivations / (currentEfficiency / 100)); //This will make the building use faster if the efficiency is higher
        }
    }
}




