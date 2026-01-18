using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int ammoAmount = 14; // Toplanınca eklenecek mermi miktarı

    public void Collect(MonoBehaviour collector)
    {
        // Hem player, hem başka bir toplayıcı için çalışsın:
        Gun gun = collector.GetComponentInChildren<Gun>();
        if (gun != null)
        {
            gun.AddAmmo(ammoAmount);
            Destroy(gameObject); // Prefabı yok et
        }
        else
        {
            Debug.LogWarning("Toplayan karakterde Gun scripti bulunamadı!");
        }
    }
}