using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Slider slider;
    public Image fillImage;      // Fill objesindeki Image (Inspector’dan ata)
    public Color fullColor = new Color(1f, 0f, 0f);        // Parlak kırmızı
    public Color lowColor = new Color(0.4f, 0f, 0f);       // Koyu kırmızı

    public void SetMaxHealth(float maxHealth)
    {
        slider.maxValue = maxHealth;
        slider.value = maxHealth;
        UpdateBarColor();
    }

    public void SetHealth(float health)
    {
        slider.value = health;
        UpdateBarColor();
    }

    private void UpdateBarColor()
    {
        float t = slider.value / slider.maxValue;
        fillImage.color = Color.Lerp(lowColor, fullColor, t);
    }
}