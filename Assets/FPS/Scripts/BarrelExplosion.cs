using UnityEngine;

public class BarrelExplosion : MonoBehaviour
{
    [Header("Patlama Ayarları")]
    public int hitsToExplode = 5;                // Kaç vuruşta patlasın
    public float explosionRadius = 5f;           // Patlama yarıçapı
    public GameObject explosionEffect;           // Patlama partikül prefabı

    private int currentHits = 0;                 // Şu ana kadar kaç kere vuruldu
    private bool hasExploded = false;            // Çift patlamayı engelle

    /// <summary>
    /// Raycast veya başka bir şekilde varile vurulduğunda çağrılır.
    /// </summary>
    public void TakeHit()
    {
        if (hasExploded) return;

        currentHits++;
        if (currentHits >= hitsToExplode)
            Explode();
    }

    void Explode()
    {
        hasExploded = true;

        // Patlama efekti oluştur (varsa)
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        // Patlama alanındaki objeleri bul
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider col in hitColliders)
        {
            // Düşmanı öldür
            EnemyHealth enemy = col.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(9999); // Direkt öldür
                continue; // Aynı objede hem EnemyHealth hem CharacterHealth varsa tekrar hasar vermesin
            }

            // Player'ı öldür
            CharacterHealth player = col.GetComponent<CharacterHealth>();
            if (player != null && player.CompareTag("Player"))
            {
                player.TakeDamage(9999); // Direkt öldür
            }
        }

        // Varili yok et
        Destroy(gameObject);
    }

    // Editörde patlama alanını görebilmek için:
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}