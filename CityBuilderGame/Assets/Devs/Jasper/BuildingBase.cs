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

    public GameObject Tutorialpanel;

    [Header("Upgrade Info")]
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI UpgradeText;
    public TextMeshProUGUI UpgradeRequirmentsText;
    public TextMeshProUGUI CurrentOutputText;
    public TextMeshProUGUI NextOutputText;
    public TextMeshProUGUI NextLevelText;

    [Range(0, 150)]
    public int currentEfficiency = 100;
    public int buildingLevel = 1;
    public int maxBuildingLevel = 3;

    public int currentCount;
    public int maxCapacity;

    [Header("Production")]
    [SerializeField] private float productionTime = 7f;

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

        if (maxCapacity == 0)
            maxCapacity = 50;
        currentCount = 0;

        UpdateStorageUI();

        StartCoroutine(ProductionLoop());
    }

    virtual public void OnBuildingClicked()
    {
        OpenUI();
    }

    virtual public void OnBuildingPlaced()
    {
        GridSystem gridSystem = FindAnyObjectByType<GridSystem>();
        gridSystem.HidePreview();
        gridSystem.SetBuildingMode(false);
        Player player = FindAnyObjectByType<Player>();
        player.IsInBuildingMode = false;
    }

    virtual public void OnBuildingMoved()
    {
    }

    virtual public void OnBuildingUpgraded()
    {
        if (buildingLevel >= maxBuildingLevel && UpgradeText != null)
        {
            UpgradeText.text = "Max Level";
            NextLevelText.text = "Max Level";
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
        LevelText.text = "Lv. " + buildingLevel.ToString();
        OnBuildingUpgraded();
    }

    IEnumerator ProductionLoop()
    {
        while (true)
        {
            if (currentCount >= maxCapacity)
            {
                targetFillAmount = 0f;
                displayedFillAmount = 0f;
                if (NextFishText != null) NextFishText.text = "Storage full";

                yield return new WaitUntil(() => currentCount < maxCapacity);
            }

            targetFillAmount = 0f;
            displayedFillAmount = 0f;

            int totalSeconds = Mathf.CeilToInt(productionTime);
            for (int s = 0; s < totalSeconds; s++)
            {
                if (NextFishText != null)
                    NextFishText.text = "Next fish in: " + (totalSeconds - s) + "s";

                yield return new WaitForSeconds(1f);
                targetFillAmount = (s + 1f) / totalSeconds;
            }

            CollectItem();
        }
    }

    private void UpdateStorageUI()
    {
        if (CollectText != null) CollectText.text = "Collect " + currentCount;
        if (StoredText != null) StoredText.text = currentCount + "/" + maxCapacity;
        if (StoredFill != null) StoredFill.fillAmount = (float)currentCount / maxCapacity;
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
            currentCount = Mathf.Min(currentCount + buildingLevel, maxCapacity);
            UpdateStorageUI();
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
        if (buildingLevel == 0)
        {

        }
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

        UpdateStorageUI();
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