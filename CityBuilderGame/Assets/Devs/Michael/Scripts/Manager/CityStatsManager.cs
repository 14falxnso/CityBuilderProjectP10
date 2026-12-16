using System;
using UnityEngine;

public enum ResourceType { Metal, Bamboo, Food, Population, Wood }

public class CityStatsManager : MonoBehaviour
{
    public static CityStatsManager Instance { get; private set; }

    public event Action<ResourceType, int> OnResourceChanged;
    public event Action<ResourceType, int> OnCapacityChanged;
    public event Action<int> OnPopulationChanged;
    public event Action<int> OnLevelChanged;

    private static readonly int ResourceCount = Enum.GetValues(typeof(ResourceType)).Length;

    private readonly int[] amounts = new int[ResourceCount];
    private readonly int[] capacities = CreateDefaultCapacities();

    public int Population { get; private set; }
    public int Level { get; private set; } = 1;

    private static int[] CreateDefaultCapacities()
    {
        var caps = new int[ResourceCount];
        for (int i = 0; i < caps.Length; i++) caps[i] = int.MaxValue;
        return caps;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int Get(ResourceType type) => amounts[(int)type];

    public int GetCapacity(ResourceType type) => capacities[(int)type];

    public bool IsFull(ResourceType type) => amounts[(int)type] >= capacities[(int)type];

    public int Add(ResourceType type, int amount)
    {
        if (amount <= 0) return 0;

        int i = (int)type;
        int newAmount = (int)Mathf.Min((long)amounts[i] + amount, capacities[i]);
        int added = newAmount - amounts[i];
        amounts[i] = newAmount;

        OnResourceChanged?.Invoke(type, amounts[i]);
        return added;
    }

    public bool CanAfford(ResourceType type, int amount) => amounts[(int)type] >= amount;

    public bool Spend(ResourceType type, int amount)
    {
        if (amount <= 0) return true;

        int i = (int)type;
        if (amounts[i] < amount) return false;

        amounts[i] -= amount;
        OnResourceChanged?.Invoke(type, amounts[i]);
        return true;
    }

    public void SetCapacity(ResourceType type, int capacity)
    {
        int i = (int)type;
        capacities[i] = Mathf.Max(0, capacity);

        if (amounts[i] > capacities[i])
        {
            amounts[i] = capacities[i];
            OnResourceChanged?.Invoke(type, amounts[i]);
        }

        OnCapacityChanged?.Invoke(type, capacities[i]);
    }

    public void AddCapacity(ResourceType type, int delta)
    {
        int i = (int)type;
        long current = capacities[i] == int.MaxValue ? 0 : capacities[i];
        long newCap = Math.Max(0, current + delta);

        SetCapacity(type, (int)Math.Min(newCap, int.MaxValue));
    }

    public void AddPopulation(int amount)
    {
        Population = Mathf.Max(0, Population + amount);
        OnPopulationChanged?.Invoke(Population);
    }

    public void SetLevel(int level)
    {
        Level = level;
        OnLevelChanged?.Invoke(Level);
    }
}