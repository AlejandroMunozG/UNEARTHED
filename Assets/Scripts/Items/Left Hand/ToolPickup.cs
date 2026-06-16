using UnityEngine;

public class ToolPickup : MonoBehaviour
{
    [Header("Tool Info")]
    public string toolName = "Flashlight";

    // Choose what this world object unlocks in the inspector
    public LeftHandController.LeftToolType toolToUnlock;

    public void PickUpTool(LeftHandController leftHand)
    {
        // Tell the player's left hand script to unlock and equip this tool
        leftHand.UnlockTool(toolToUnlock);

        // TODO: Play a heavy metal click/pickup sound here

        // Destroy the world object because it is now in the player's hands
        Destroy(gameObject);
    }
}