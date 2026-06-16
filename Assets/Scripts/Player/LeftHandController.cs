using UnityEngine;

public class LeftHandController : MonoBehaviour
{
    [Header("Left Hand Tools (Drag from Hierarchy)")]
    public GameObject vialThrowerObj;
    public GameObject flashlightObj;
    public GameObject pistolObj;

    [Header("Unlocked Status")]
    public bool hasFlashlight = false;
    public bool hasPistol = false;

    public enum LeftToolType { Flashlight, Pistol }

    void Start()
    {
        // Start game with just the empty hands / vial thrower
        EquipTool(vialThrowerObj);
    }

    void Update()
    {
        // Swap tools using 1, 2, 3 (Only works if unlocked)
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipTool(vialThrowerObj);

        if (Input.GetKeyDown(KeyCode.Alpha2) && hasFlashlight)
            EquipTool(flashlightObj);

        if (Input.GetKeyDown(KeyCode.Alpha3) && hasPistol)
            EquipTool(pistolObj);
    }

    public void UnlockTool(LeftToolType toolType)
    {
        if (toolType == LeftToolType.Flashlight)
        {
            hasFlashlight = true;
            EquipTool(flashlightObj); // Auto-equip on pickup
            Debug.Log("Flashlight Unlocked!");
        }
        else if (toolType == LeftToolType.Pistol)
        {
            hasPistol = true;
            EquipTool(pistolObj); // Auto-equip on pickup
            Debug.Log("Pistol Unlocked!");
        }
    }

    private void EquipTool(GameObject activeTool)
    {
        // Turn everything off safely (The null checks prevent crashes if slots are empty!)
        if (vialThrowerObj != null) vialThrowerObj.SetActive(false);
        if (flashlightObj != null) flashlightObj.SetActive(false);
        if (pistolObj != null) pistolObj.SetActive(false);

        // Turn selected tool on
        if (activeTool != null)
        {
            activeTool.SetActive(true);
        }
    }
}