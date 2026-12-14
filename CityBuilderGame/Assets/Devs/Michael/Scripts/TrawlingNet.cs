using UnityEngine;

public class TrawlingNet : BuildingBase
{
    private float countTime;
    [SerializeField] private float radius = 1f;

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the trawling building when clicked
        bigTabUI.SetActive(true);
        Debug.Log("TrawlingNet clicked!");
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
        // Additional logic specific to the trawling building when placed
        Debug.Log("TrawlingNet placed!");
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
        // Additional logic specific to the trawling building when moved
        Debug.Log("TrawlingNet moved!");
    }

    public override void OnBuildingUpgraded()
    {
        base.OnBuildingUpgraded();
        // Additional logic specific to the trawling building when upgraded
        buildingLevel++;

        if (buildingLevel >= 3)
        {
            upgradeButton.SetActive(false);
        }
    }

    private void CatchResources()
    {
        Collider[] resources = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider resource in resources)
        {
            // krijgt resources en word toegevoegd
            switch (resource.tag)
            {
                case "Bamboo":
                    CityStatsManager.instance.bamboo++;
                    break;
                case "Metal":
                    CityStatsManager.instance.metal++;
                    break;
                case "Wood":
                    CityStatsManager.instance.wood++;
                    break;
                default:
                    continue; // geen resource, niet destroyen
            }
            Debug.Log("Ragbaarobject: " +  resource.tag);
            Destroy(resource.gameObject);
        }
    }
}