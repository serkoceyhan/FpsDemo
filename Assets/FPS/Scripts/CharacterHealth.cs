using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    public bool isDead = false;

    [Header("UI")]
    public HealthBarUI healthBarUI; // Inspector’dan atayacaksın

    void Start()
    {
        currentHealth = maxHealth;
        if (healthBarUI != null)
            healthBarUI.SetMaxHealth(maxHealth);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        if (healthBarUI != null)
            healthBarUI.SetHealth(currentHealth);

        if (currentHealth <= 0f && !isDead)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " öldü!");

        // Sadece Player için fade ekran çağır:
        if (CompareTag("Player"))
        {
            PlayerDeathUI deathUI = FindObjectOfType<PlayerDeathUI>();
            if (deathUI != null)
                deathUI.ShowDeathScreen();
            // Time.timeScale = 0f; // Dilersen burada oyunu da durdurabilirsin
        }

        // Düşmansa otomatik yok etmek için:
        // else
        //     Destroy(gameObject);
    }
}