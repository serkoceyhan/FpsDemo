using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;
    public GameObject ammoPickupPrefab; // Inspector'dan ammo prefabını atayacaksın
    public ElevatorManager elevatorManager; // (yeni eklendi!)

    private EnemyAI enemyAI;
    private bool isDead = false; // Çift ölüm ve tekrar ammo drop engeli

    void Start()
    {
        enemyAI = GetComponent<EnemyAI>();

        // Eğer Inspector’dan atanmadıysa, otomatik bulsun:
        if (elevatorManager == null)
            elevatorManager = FindObjectOfType<ElevatorManager>();
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return; // Zaten öldüyse tekrar çalışmasın

        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true; // Sadece 1 kez ölür

        if (enemyAI != null)
            enemyAI.Die();

        // Sadece burada ammo prefab instantiate edilir
        if (ammoPickupPrefab != null)
            Instantiate(ammoPickupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

        // ASANSÖR MANAGER'A BİLDİR!
        if (elevatorManager != null)
            elevatorManager.OnEnemyDied(this);
    }
}