using TMPro;
using UnityEngine;

public class InGameUIScript : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI levelAmountText;
    [SerializeField] private TextMeshProUGUI populationAmountText;
    [SerializeField] private TextMeshProUGUI metalAmountText;
    [SerializeField] private TextMeshProUGUI bambooAmountText;
    [SerializeField] private TextMeshProUGUI foodAmountText;

    private void OnEnable()
    {
        var rm = CityStatsManager.Instance;
        rm.OnResourceChanged += HandleResourceChanged;
        rm.OnPopulationChanged += HandlePopulationChanged;
        rm.OnLevelChanged += HandleLevelChanged;

        HandleLevelChanged(rm.Level);
        HandlePopulationChanged(rm.Population);
        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            HandleResourceChanged(type, rm.Get(type));
    }

    private void OnDisable()
    {
        var rm = CityStatsManager.Instance;
        if (rm == null) return;
        rm.OnResourceChanged -= HandleResourceChanged;
        rm.OnPopulationChanged -= HandlePopulationChanged;
        rm.OnLevelChanged -= HandleLevelChanged;
    }

    private void HandleResourceChanged(ResourceType type, int amount)
    {
        switch (type)
        {
            case ResourceType.Metal: metalAmountText.text = amount.ToString(); break;
            case ResourceType.Bamboo: bambooAmountText.text = amount.ToString(); break;
            case ResourceType.Food: foodAmountText.text = amount.ToString(); break;
        }
    }

    private void HandlePopulationChanged(int amount) => populationAmountText.text = amount.ToString();
    private void HandleLevelChanged(int level) => levelAmountText.text = level.ToString();
}