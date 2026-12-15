using System.Collections;
using TMPro;
using UnityEngine;
public abstract class BuildingBase : MonoBehaviour
{
    [Header("UI Info")]
    public GameObject UpgradeButton;
    public GameObject CollectButton;
    public GameObject ManageButton;

    [Range(0, 150)]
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
        OpenBuildingDetailTab();
    }

    virtual public void OnBuildingPlaced()
    {
    }

    virtual public void OnBuildingMoved()
    {
    }

    virtual public void OnBuildingUpgraded()
    {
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

    virtual public void CollectItem()
    {
        if (currentCount < maxCapacity)
        {
            Debug.Log("Item gevangen!");
            currentCount++;
        }
        else
        {
            StartCoroutine(ShowNotification());
        }
    }

    protected IEnumerator ShowNotification()
    {
        if (notificationUI == null || notificationTextUI == null) yield break;

        notificationUI.SetActive(true);
        notificationTextUI.text = "Can't collect materials";
        yield return new WaitForSeconds(2);
        notificationUI.SetActive(false);
    }

    public void OpenBuildingDetailTab()
    {
        if (UpgradeButton == null || CollectButton == null || ManageButton == null) return;

        UpgradeButton.SetActive(true);
        CollectButton.SetActive(true);
        ManageButton.SetActive(true);
    }

    public void CloseBuildingUI()
    {
        if (UpgradeButton != null) UpgradeButton.SetActive(false);
        if (CollectButton != null) CollectButton.SetActive(false);
        if (ManageButton != null) ManageButton.SetActive(false);
    }

    virtual public void CollectStoredItems()
    {
        if (currentCount <= 0) return;
        if (CityStatsManager.Instance == null) return;

        int added = CityStatsManager.Instance.Add(ProducedResource, currentCount);
        currentCount -= added;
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
}