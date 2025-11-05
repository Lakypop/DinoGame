using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Настройка инвентаря")]
    public GameObject inventoryWindow;
    public KeyCode inventoryKey = KeyCode.I;
    
    void Start()
    {
        // Гарантируем что инвентарь закрыт при старте
        if (inventoryWindow != null)
        {
            inventoryWindow.SetActive(false);
        }
    }
    
    void Update()
    {
        // Открываем/закрываем инвентарь по кнопке I
        if (Input.GetKeyDown(inventoryKey))
        {
            if (inventoryWindow.activeSelf)
            {
                CloseInventory();
            }
            else
            {
                OpenInventory();
            }
        }
    }
    
    public void OpenInventory()
    {
        inventoryWindow.SetActive(true);
        Debug.Log("Открыт инвентарь");
    }
    
    void CloseInventory()
    {
        inventoryWindow.SetActive(false);
        Debug.Log("Закрыт инвентарь");
    }
    
    // Метод для кнопки закрытия в UI
    public void OnCloseButtonClick()
    {
        CloseInventory();
    }
}