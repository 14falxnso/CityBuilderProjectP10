using System.Collections;
using TMPro;
using UnityEngine;

public class FishingHut : BuildingBase
{
    private float countTime;
    [SerializeField] private float radius = 1f;

    private int foodCapacity;
    private int maxCapacity;

    [Header("Notificatie")]
    [SerializeField] private GameObject notificationUI;
    [SerializeField] private TextMeshProUGUI notificationTextUI;

    private void Start()
    {
        StartCoroutine(UseBuidling());
        foodCapacity = 0;
        maxCapacity = 10;
    }
    private void Update()
    {
        countTime += Time.deltaTime;
    }

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        // Additional logic specific to the fishing building when clicked
        bigTabUI.SetActive(true);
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
        // Additional logic specific to the fishing building when upgraded
        buildingLevel++;

        if (buildingLevel >= 3)
        {
            upgradeButton.SetActive(false);
        }
    }

    private void CollectFood() // zonder visuals
    {
        if (foodCapacity <= maxCapacity)
        {
            Debug.Log("Fih gevangen!");
            foodCapacity++;
        }
        else
        {
            ShowNotification();
        }

    }

    IEnumerator UseBuidling()
    {
        while (true)
        {
            yield return new WaitForSeconds(7f);
            CollectFood();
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