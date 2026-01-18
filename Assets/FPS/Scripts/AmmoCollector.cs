using UnityEngine;

public class AmmoCollector : MonoBehaviour
{
    private AmmoPickup nearbyPickup;

    void Update()
    {
        // Sağ tık ile mermi toplama (nearbyPickup varsa)
        if (nearbyPickup != null && Input.GetMouseButtonDown(1))
        {
            nearbyPickup.Collect(this);
            nearbyPickup = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Mermi prefabına girince toplanabilir olarak ata
        AmmoPickup pickup = other.GetComponent<AmmoPickup>();
        if (pickup != null)
            nearbyPickup = pickup;
    }

    private void OnTriggerExit(Collider other)
    {
        // Alandan çıkınca sıfırla
        AmmoPickup pickup = other.GetComponent<AmmoPickup>();
        if (pickup != null && pickup == nearbyPickup)
            nearbyPickup = null;
    }
}