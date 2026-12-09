using UnityEngine;
using UnityEngine.Tilemaps;

public class Player : MonoBehaviour
{
    [SerializeField] private Tile gebouwOmTeBouwen;
    [SerializeField] private Grid grid;
    [SerializeField] private bool isInBuildingMode = false;

    public bool IsInBuildingMode
    {
        get { return isInBuildingMode; }
        set { isInBuildingMode = value; }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            isInBuildingMode = !isInBuildingMode;
            Debug.Log("Building mode toggled: " + isInBuildingMode);
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (isInBuildingMode)
            {

            }
            else
            {
                Debug.Log("Not in building mode. Cannot place building.");
            }
        }





    }
}