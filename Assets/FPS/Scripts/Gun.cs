using UnityEngine;
using System.Collections;
using TMPro;

public class Gun : MonoBehaviour
{
    [Header("Gun Components")]
    public Transform firePoint;
    public ParticleSystem muzzleFlash;
    public LineRenderer bulletLine;
    public Light muzzleLight; // Inspector’dan ekle

    [Header("Shooting")]
    public float range = 50f;
    public float fireRate = 10f;
    public float damage = 25f;

    [Header("Ammo System")]
    public int magazineSize = 14;
    public int totalMagazines = 3;
    public int currentAmmo;
    public int totalAmmo;
    public bool isReloading = false;

    [Header("UI")]
    public TMP_Text ammoText;

    private float nextFireTime = 0f;

    void Start()
    {
        currentAmmo = magazineSize;
        totalAmmo = (magazineSize * totalMagazines) - magazineSize;
        if (muzzleLight != null)
            muzzleLight.enabled = false; // Başlangıçta kapalı
    }

    void Update()
    {
        // SADECE eldeki (aktif) silah input alsın!
        if (!gameObject.activeInHierarchy) return;
        if (isReloading) return;

        // Ateş etme
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && currentAmmo > 0)
        {
            nextFireTime = Time.time + 1f / fireRate;
            Shoot();
            currentAmmo--;
        }

        // Reload
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (currentAmmo < magazineSize && totalAmmo > 0)
                StartCoroutine(Reload());
        }

        // Ammo UI
        if (ammoText != null)
            ammoText.text = $"{currentAmmo} / {totalAmmo}";
    }

    void Shoot()
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (muzzleLight != null)
            StartCoroutine(MuzzleFlashLight());

        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;
        Vector3 endPos = firePoint.position + ray.direction * range;

        if (Physics.Raycast(ray, out hit, range))
        {
            endPos = hit.point;

            // 1. Önce patlayan varil kontrolü (varsa önce patlatılır)
            BarrelExplosion barrel = hit.collider.GetComponent<BarrelExplosion>();
            if (barrel != null)
                barrel.TakeHit();

            // 2. Düşman karakter health kontrolü
            CharacterHealth ch = hit.collider.GetComponent<CharacterHealth>();
            if (ch != null)
                ch.TakeDamage(damage);

            // 3. Eğer hala eski EnemyHealth kullanan düşman varsa
            EnemyHealth enemy = hit.collider.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }

        if (bulletLine != null)
            StartCoroutine(ShowBulletLine(firePoint.position, endPos));
    }

    IEnumerator MuzzleFlashLight()
    {
        muzzleLight.enabled = true;
        yield return new WaitForSeconds(0.04f); // Çok kısa bir süre
        muzzleLight.enabled = false;
    }

    IEnumerator ShowBulletLine(Vector3 start, Vector3 end)
    {
        bulletLine.enabled = true;
        bulletLine.SetPosition(0, start);
        bulletLine.SetPosition(1, end);
        yield return new WaitForSeconds(0.03f);
        bulletLine.enabled = false;
    }

    IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(1f); // reload süresi
        int ammoToLoad = Mathf.Min(magazineSize - currentAmmo, totalAmmo);
        currentAmmo += ammoToLoad;
        totalAmmo -= ammoToLoad;
        isReloading = false;
    }

    public void AddAmmo(int amount)
    {
        totalAmmo += amount;
    }
}
