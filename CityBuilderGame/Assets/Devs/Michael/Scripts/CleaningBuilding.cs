using TMPro;
using UnityEngine;

public class CleaningBuilding : BuildingBase
{
    private float countTime;

    [SerializeField] private float radius = 5f;

    [SerializeField] private TextMeshProUGUI informationText;

    [SerializeField] private GameObject waterObject;

    
    

    private void Start()
    {
        statisticsUI.SetActive(true);
        bigTabUI.SetActive(false);
    }
    private void Update()
    {
        countTime += Time.deltaTime;
        if (countTime >= 20 ) // je moet het wel bijhouden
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

        CleanArea();
    }

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the cleaning building when clicked
        bigTabUI.SetActive(true);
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
        buildingLevel++;
        if (buildingLevel == 2)
        {
            currentEfficiency = 50;
            radius = 10f;
        }
        else if (buildingLevel == 3)
        {
            currentEfficiency = 100;
            radius = 15f;
        }
        Debug.Log("Cleaning building upgraded!");

        if (buildingLevel >= 3)
        {
            upgradeButton.SetActive(false);
        }
    }

    private void CleanArea()
    {
        Collider[] objectsInRadius = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider obj in objectsInRadius)
        {
            // krijgt resources en word toegevoegd 
            waterObject = obj.gameObject;
        }
    }

    private void OpenBuildingDetailTab()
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



    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, buildingLevel * 5f);
    }
}
