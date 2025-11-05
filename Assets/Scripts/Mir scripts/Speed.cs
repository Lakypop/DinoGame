using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Speed : MonoBehaviour
{
    [Header("Ability Settings")]
    public float cooldownTime = 5f;
    public KeyCode hotkey = KeyCode.G;
    
    [Header("UI References")]
    public Image abilityImage;
    public Text cooldownText;
    public Button abilityButton; // Добавляем Button компонент
    
    private bool isCooldown = false;
    private float currentCooldown;
    
    void Start()
    {
        // Настраиваем кнопку
        if (abilityButton != null)
        {
            abilityButton.onClick.AddListener(UseAbility);
        }
        
        // Скрываем текст перезарядки при старте
        if (cooldownText != null)
            cooldownText.gameObject.SetActive(false);
    }
    
    void Update()
    {
        // Обработка горячей клавиши
        if (Input.GetKeyDown(hotkey) && !isCooldown)
        {
            UseAbility();
        }
        
        // Обновление таймера перезарядки
        if (isCooldown)
        {
            currentCooldown -= Time.deltaTime;
            
            if (cooldownText != null)
            {
                cooldownText.text = Mathf.Ceil(currentCooldown).ToString();
            }
            
            if (currentCooldown <= 0)
            {
                ResetCooldown();
            }
        }
    }
    
    public void UseAbility()
    {
        if (isCooldown) return;
        
        // Активация способности
        Debug.Log($"Ability {gameObject.name} used!");
        
        // Здесь можно добавить эффект способности
        StartCoroutine(AbilityEffect());
        
        // Запуск перезарядки
        StartCooldown();
    }
    
    private void StartCooldown()
    {
        isCooldown = true;
        currentCooldown = cooldownTime;
        
        // Визуальные эффекты перезарядки
        if (abilityImage != null)
        {
            abilityImage.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
        }
        
        if (abilityButton != null)
        {
            abilityButton.interactable = false;
        }
        
        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(true);
            cooldownText.text = Mathf.Ceil(currentCooldown).ToString();
        }
    }
    
    private void ResetCooldown()
    {
        isCooldown = false;
        currentCooldown = 0;
        
        // Возвращаем нормальный вид способности
        if (abilityImage != null)
        {
            abilityImage.color = Color.white;
        }
        
        if (abilityButton != null)
        {
            abilityButton.interactable = true;
        }
        
        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(false);
        }
    }
    
    private IEnumerator AbilityEffect()
    {
        // Пример эффекта способности - мигание
        if (abilityImage != null)
        {
            Color originalColor = abilityImage.color;
            abilityImage.color = Color.yellow;
            yield return new WaitForSeconds(0.2f);
            
            if (isCooldown) // Если перезарядка началась
                abilityImage.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
            else
                abilityImage.color = originalColor;
        }
    }
    
    // Метод для принудительного сброса перезарядки (можно использовать для тестов)
    public void ForceResetCooldown()
    {
        ResetCooldown();
    }
}