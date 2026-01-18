using UnityEngine;
using System.Collections;

public class EnemyGun : MonoBehaviour
{
    public Transform firePoint;
    public ParticleSystem muzzleFlash;
    public LineRenderer bulletLine;
    public Light muzzleLight;                 // Inspector’dan ata (isteğe bağlı)
    public float range = 50f;
    public float fireRate = 1f;
    public float damage = 10f;
    public LayerMask playerLayer;
    public Transform playerAimTarget;         // PLAYER'ın gövdesi, inspector’dan ata

    private float nextFireTime = 0f;

    public void TryShootAtPlayer(Transform player)
    {
        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / fireRate;
            Shoot(player);
        }
    }

    void Shoot(Transform player)
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (muzzleLight != null)
            StartCoroutine(MuzzleFlashLight());

        Vector3 target = playerAimTarget != null ? playerAimTarget.position : (player.position + Vector3.up * 1f);
        Vector3 dir = (target - firePoint.position).normalized;

        RaycastHit hit;
        Vector3 endPos = firePoint.position + dir * range;

        if (Physics.Raycast(firePoint.position, dir, out hit, range, playerLayer))
        {
            endPos = hit.point;
            CharacterHealth ch = hit.collider.GetComponent<CharacterHealth>();
            if (ch != null)
                ch.TakeDamage(damage);
        }

        if (bulletLine != null)
            StartCoroutine(ShowBulletLine(firePoint.position, endPos));

        Debug.DrawRay(firePoint.position, dir * 10f, Color.red, 1f);
    }

    IEnumerator ShowBulletLine(Vector3 start, Vector3 end)
    {
        bulletLine.enabled = true;
        bulletLine.SetPosition(0, start);
        bulletLine.SetPosition(1, end);
        yield return new WaitForSeconds(0.03f);
        bulletLine.enabled = false;
    }

    IEnumerator MuzzleFlashLight()
    {
        muzzleLight.enabled = true;
        yield return new WaitForSeconds(0.04f);
        muzzleLight.enabled = false;
    }
}
