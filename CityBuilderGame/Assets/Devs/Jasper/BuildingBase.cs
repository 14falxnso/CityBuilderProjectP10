using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class BuildingBase : MonoBehaviour, IBuilding
{
    [Header("UI Info")]
    public GameObject DetailsUI;
    public Image StoredFill;
    public Image NextFishFill;
    public TextMeshProUGUI NextFishText;
    public TextMeshProUGUI StoredText;
    public TextMeshProUGUI CollectText;
    public TextMeshProUGUI UpgradeText;
    public TextMeshProUGUI UpgradeRequirmentsText;

    [Range(0, 150)]
    public int currentEfficiency = 100;
    public int buildingLevel = 1;
    public int maxBuildingLevel = 3;

    public int currentCount;
    public int maxCapacity;

    [Header("Notificatie")]
    [SerializeField] private GameObject notificationUI;
    [SerializeField] private TextMeshProUGUI notificationTextUI;

    [Header("Fill Settings")]
    private float targetFillAmount;
    private float displayedFillAmount;
    [SerializeField] private float smoothSpeed = 5f;

    public GridSystem.Placement Placement { get; set; }
    protected abstract ResourceType ProducedResource { get; }

    protected virtual void Awake()
    {
        if (DetailsUI != null) DetailsUI.SetActive(false);
        CollectText.text = "Collect " + currentCount.ToString();
        StoredText.text = currentCount.ToString() + "/" + maxCapacity.ToString();
        StoredFill.fillAmount = (float)currentCount / maxCapacity;

        StartCoroutine(UseBuidling());
        StartCoroutine(BuildingTimer());
        currentCount = 0;
        if (maxCapacity == 0)
            maxCapacity = 50;
    }

    virtual public void OnBuildingClicked()
    {
        OpenUI();
    }

    virtual public void OnBuildingPlaced()
    {
    }

    virtual public void OnBuildingMoved()
    {
    }

    virtual public void OnBuildingUpgraded()
    {
        if (buildingLevel >= maxBuildingLevel && UpgradeText != null)
        {
            UpgradeText.text = "Max Level";
            UpgradeRequirmentsText.text = null;
        }
    }

    public void UpgradeBuilding()
    {
        if (buildingLevel >= maxBuildingLevel)
        {
            Debug.Log("Building is already at max level.");
            return;
        }
        buildingLevel++;
        OnBuildingUpgraded();
    }

    IEnumerator UseBuidling()
    {
        while (true)
        {
            yield return new WaitForSeconds(7f);
            displayedFillAmount = 0f;
            targetFillAmount = 0f;
            CollectItem();
        }
    }

    IEnumerator BuildingTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            FillTimer();
        }
    }

    private void FillTimer()
    {
        if (NextFishFill != null)
        {
            targetFillAmount += 1f / 7f;
            NextFishText.text = "Next fish in: " + Mathf.CeilToInt((1f - targetFillAmount) * 7f).ToString() + " s";
        }
    }

    private void Update()
    {
        if (NextFishFill == null) return;

        displayedFillAmount = Mathf.Lerp(displayedFillAmount, targetFillAmount, smoothSpeed * Time.deltaTime);
        NextFishFill.fillAmount = displayedFillAmount;
    }

    virtual public void CollectItem()
    {
        if (currentCount < maxCapacity)
        {
            Debug.Log("Item gevangen!");

            currentCount++;
            CollectText.text = "Collect " + currentCount.ToString();
            StoredText.text = currentCount.ToString() + "/" + maxCapacity.ToString();
            StoredFill.fillAmount = (float)currentCount / maxCapacity;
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

    public void OpenUI()
    {
        DetailsUI.SetActive(true);
    }

    public void CloseBuildingUI()
    {
        DetailsUI.SetActive(false);
    }

    virtual public void CollectStoredItems()
    {
        if (currentCount <= 0) return;
        if (CityStatsManager.Instance == null) return;

        int added = CityStatsManager.Instance.Add(ProducedResource, currentCount);
        currentCount -= added;

        CollectText.text = "Collect " + currentCount.ToString();
        StoredText.text = currentCount.ToString() + "/" + maxCapacity.ToString();
        StoredFill.fillAmount = (float)currentCount / maxCapacity;
    }

    public bool OwnsUIObject(GameObject go)
    {
        return IsPartOf(go, DetailsUI);
    }

    private static bool IsPartOf(GameObject go, GameObject root)
    {
        return root != null && go.transform.IsChildOf(root.transform);
    }

    public void OpenDetailsUI()
    {
        if (DetailsUI != null)
        {
            DetailsUI.SetActive(true);
        }
    }
}