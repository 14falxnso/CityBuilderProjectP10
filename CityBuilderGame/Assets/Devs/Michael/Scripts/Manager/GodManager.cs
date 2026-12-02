using UnityEngine;

public class GodManager : MonoBehaviour
{
    // link aan de city stats
    // link aan buildingManager? -> kan zien welke gebouwen je hebt

    private string[] godModes = // time to go godmode
    {
        "Sea", "Wisdom" , "Food", "Fertility" , "Material girl"
    };

    private void SeaMode()
    {
        // efficiency van cleaningbuilding +20%
    }
    private void WisdomMode()
    {
        // efficiency van research kosten +20%
    }
    private void FoodMode()
    {
        // efficiency van food storage / building +20%
    }
    private void FertilityMode() 
    {
        // populatie gaat omhoog
    }
    private void MaterialGirlMode()
    {
        // efficiency van materialbuilding +20%
    }
}
