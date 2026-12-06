using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private TMP_Text foodText;

    void Update()
    {
        if (PlayerInventory.Instance == null)
        {
            return;
        }

        // hide inventory during letters and ending
        inventoryPanel.SetActive(Time.timeScale != 0f);

        // display current food count
        foodText.text = "Food: " + PlayerInventory.Instance.foodCount;
    }
}
