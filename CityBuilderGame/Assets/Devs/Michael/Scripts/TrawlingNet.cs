using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrawlingNet : BuildingBase
{
    private float countTime;
    [SerializeField] private float radius = 1f;

    private int bambooCapacity;
    private int metalCapacity;
    private int woodCapacity;

    private int maxCapacity;

    private string[] materials = {"Bamboo", "Metal", "Wood"};

    [Header("Notificatie")]
    [SerializeField] private GameObject notificationUI;
    [SerializeField] private TextMeshProUGUI notificationTextUI;

    [SerializeField] private Button collectButton;


    private void Update()
    {
        countTime += Time.deltaTime;
    }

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

    private void RandomizedMaterialCollector()
    {
        if ( bambooCapacity <= maxCapacity || metalCapacity <= maxCapacity || woodCapacity <= maxCapacity)
        {
            if (countTime >= 7) // later veranderd worden???
            {
                int randomMaterial = Random.Range(0, materials.Length);
                switch (randomMaterial)
                {
                    case 0:
                        bambooCapacity++;
                        break;
                    case 1:
                        metalCapacity++;
                        break;
                    case 2:
                        woodCapacity++;
                        break;
                    default:
                        break;
                }
                randomMaterial = 0;
            }

            countTime = 0;
        } else
        {
            ShowNotification();
            Debug.Log("kan niet gedaan worden");
            
        }
    }

    IEnumerator ShowNotification()
    {
        notificationUI.SetActive(true);
        notificationTextUI.text = "Can't collect materials";
        yield return new WaitForSeconds(2);
        notificationUI.SetActive(false);
    }
}