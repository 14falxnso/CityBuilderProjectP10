using System.Collections;
using TMPro;
using UnityEngine;
public abstract class BuildingBase : MonoBehaviour
{
    [Header("UI Info")]
    public GameObject UpgradeButton;
    public GameObject CollectButton;
    public GameObject ManageButton;

    [Range(0, 150)] // 100 is normaal, 150 is ff als max
    public int currentEfficiency = 100;
    public int buildingLevel = 1;

    public int currentCount;
    public int maxCapacity;

    [Header("Notificatie")]
    [SerializeField] private GameObject notificationUI;
    [SerializeField] private TextMeshProUGUI notificationTextUI;

    public GridSystem.Placement Placement { get; set; }
    protected abstract ResourceType ProducedResource { get; }

    protected virtual void Awake()
    {
        if (UpgradeButton != null) UpgradeButton.SetActive(false);
        if (CollectButton != null) CollectButton.SetActive(false);
        if (ManageButton != null) ManageButton.SetActive(false);

        StartCoroutine(UseBuidling());
        currentCount = 0;
        maxCapacity = 100;
    }
    virtual public void OnBuildingClicked()
    {
        OpenBuildingDetailTab(); //OPENT DE GAVE UI
    }

    public bool OwnsUIObject(GameObject go)
    {
        return IsPartOf(go, UpgradeButton)
            || IsPartOf(go, CollectButton)
            || IsPartOf(go, ManageButton);
    }

    private static bool IsPartOf(GameObject go, GameObject root)
    {
        return root != null && go.transform.IsChildOf(root.transform);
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

    IEnumerator UseBuidling()
    {
        while (true)
        {
            yield return new WaitForSeconds(7f);
            CollectItem();
        }
    }

    virtual public void CollectItem() // zonder visuals
    {
        if (currentCount <= maxCapacity)
        {
            Debug.Log("Item gevangen!");
            currentCount++;
        }
        else
        {
            StartCoroutine(ShowNotification());
        }

    }

    IEnumerator ShowNotification()
    {
        notificationUI.SetActive(true);
        notificationTextUI.text = "Can't collect materials";
        yield return new WaitForSeconds(2);
        notificationUI.SetActive(false);
    }

    public void OpenBuildingDetailTab()
    {
        if (UpgradeButton == null || CollectButton == null || ManageButton == null) return;
        else
        {
            UpgradeButton.SetActive(true);
            CollectButton.SetActive(true);
            ManageButton.SetActive(true);
        }
    }

    public void CloseBuildingUI()
    {
        UpgradeButton.SetActive(false);
        CollectButton.SetActive(false);
        ManageButton.SetActive(false);
    }

    public void CollectStoredItems()
    {
        if (currentCount <= 0) return;
        Debug.Log($"Collected {currentCount} {ProducedResource}");
        CityStatsManager.Instance.Add(ProducedResource, currentCount);
        currentCount = 0;
        //CloseBuildingUI();
    }
}