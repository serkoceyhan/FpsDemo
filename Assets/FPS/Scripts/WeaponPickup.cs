using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public int weaponIndex;

    public void Pickup(MonoBehaviour collector)
    {
        WeaponManager wm = collector.GetComponentInChildren<WeaponManager>();
        if (wm != null)
        {
            wm.PickupWeapon(weaponIndex);
            Destroy(gameObject);
        }
    }
}