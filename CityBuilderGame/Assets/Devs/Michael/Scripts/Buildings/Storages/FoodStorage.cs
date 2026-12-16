public class FoodStorage : StoragesBase, IBuilding
{
    protected override ResourceType StoredResource => ResourceType.Food;
}