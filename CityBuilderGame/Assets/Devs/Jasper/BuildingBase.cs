using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public abstract class BuildingBase : MonoBehaviour
{
    public int TimeBetweenActivations = 10;

    [Header("UI Info")]
    public GameObject statisticsUI;
    public GameObject bigTabUI;
    public GameObject upgradeButton;

    [Range(0, 150)] // 100 is normaal, 150 is ff als max
    public int currentEfficiency = 100;

    public int buildingLevel = 1;

    public GridSystem.Placement Placement { get; set; }

    protected virtual void Awake()
    {
        if (statisticsUI != null) statisticsUI.SetActive(false);
        if (bigTabUI != null) bigTabUI.SetActive(false);

        if (upgradeButton != null)
        {
            Button btn = upgradeButton.GetComponent<Button>();
            if (btn != null) btn.onClick.AddListener(UpgradeBuilding);
        }
    }

    private void Start()
    {
        StartCoroutine(DelayAction());
    }

    virtual public void OnBuildingClicked()
    {
        OpenBuildingDetailTab(); //OPENT DE GAVE UI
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

    public void UpgradeBuilding()
    {
        buildingLevel++;
        OnBuildingUpgraded();
    }

    public void OpenBuildingDetailTab()
    {
        if (statisticsUI == null || bigTabUI == null) return;

        if (statisticsUI.activeSelf)
        {
            statisticsUI.SetActive(false);
            bigTabUI.SetActive(true);
        }
        else
        {
            bigTabUI.SetActive(false);
            statisticsUI.SetActive(true);
        }
    }

    public void CloseBuildingUI()
    {
        if (statisticsUI != null) statisticsUI.SetActive(false);
        if (bigTabUI != null) bigTabUI.SetActive(false);
    }

    IEnumerator DelayAction()
    {
        while (true)
        {
            if (currentEfficiency <= 0)
            {
                yield return null; // efficiency 0 = building is paused, check again next frame
                continue;
            }

            float efficiency = currentEfficiency / 100f;
            yield return new WaitForSeconds(TimeBetweenActivations / efficiency);

            BuildingUse();
        }
    }
}