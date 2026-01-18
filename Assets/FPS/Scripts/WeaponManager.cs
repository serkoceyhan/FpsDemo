using UnityEngine;
using TMPro; // AmmoText için!

public class WeaponManager : MonoBehaviour
{
    public Transform weaponHolder;
    public GameObject[] weaponPrefabs; // [0]=Silah1, [1]=Silah2...
    public TMP_Text ammoText;           // Canvas'taki ammo UI objesini Inspector'dan buraya ata!

    private GameObject[] ownedWeapons;
    private int currentWeaponIndex = 0;

    void Start()
    {
        ownedWeapons = new GameObject[weaponPrefabs.Length];

        // Oyuna başlarken sadece Silah1 instantiate edilir
        ownedWeapons[0] = Instantiate(weaponPrefabs[0], weaponHolder);
        ownedWeapons[0].transform.localPosition = Vector3.zero;
        ownedWeapons[0].transform.localRotation = Quaternion.identity;

        // Gun.cs'deki ammoText'i kodla ata
        Gun gun = ownedWeapons[0].GetComponent<Gun>();
        if (gun != null)
            gun.ammoText = ammoText;

        EquipWeapon(0);
    }

    void Update()
    {
        // 1,2 tuşlarıyla silah seçme
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipWeapon(0);

        if (Input.GetKeyDown(KeyCode.Alpha2) && ownedWeapons.Length > 1 && ownedWeapons[1] != null)
            EquipWeapon(1);
    }

    public void PickupWeapon(int index)
    {
        if (ownedWeapons[index] == null)
        {
            ownedWeapons[index] = Instantiate(weaponPrefabs[index], weaponHolder);
            ownedWeapons[index].transform.localPosition = Vector3.zero;
            ownedWeapons[index].transform.localRotation = Quaternion.identity;

            // Gun.cs'deki ammoText'i kodla ata!
            Gun gun = ownedWeapons[index].GetComponent<Gun>();
            if (gun != null)
                gun.ammoText = ammoText;

            ownedWeapons[index].SetActive(false);
        }
        EquipWeapon(index);
    }

    void EquipWeapon(int index)
    {
        for (int i = 0; i < ownedWeapons.Length; i++)
        {
            if (ownedWeapons[i] != null)
                ownedWeapons[i].SetActive(i == index);
        }
        currentWeaponIndex = index;
    }
}
