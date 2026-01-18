using UnityEngine;

public class WeaponPickupController : MonoBehaviour
{
    private WeaponPickup nearbyPickup;

    void Update()
    {
        if (nearbyPickup != null && Input.GetKeyDown(KeyCode.E))
        {
            nearbyPickup.Pickup(this);
            nearbyPickup = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        WeaponPickup pickup = other.GetComponent<WeaponPickup>();
        if (pickup != null)
            nearbyPickup = pickup;
    }

    private void OnTriggerExit(Collider other)
    {
        WeaponPickup pickup = other.GetComponent<WeaponPickup>();
        if (pickup != null && pickup == nearbyPickup)
            nearbyPickup = null;
    }
}