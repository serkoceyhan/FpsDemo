using UnityEngine;
using System.Collections.Generic;

public class ElevatorManager : MonoBehaviour
{
    public ElevatorDoor elevatorDoor; // Asansör kapısı scripti (Inspector’dan ata)
    public List<EnemyHealth> enemies = new List<EnemyHealth>();

    void Start()
    {
        // Eğer elle atamak istemiyorsan otomatik topla:
        if (enemies.Count == 0)
        {
            enemies.AddRange(FindObjectsOfType<EnemyHealth>());
        }
    }

    public bool CanOpenElevator()
    {
        return enemies.Count == 0;
    }

    public void OnEnemyDied(EnemyHealth enemy)
    {
        if (enemies.Contains(enemy))
            enemies.Remove(enemy);

        // KAPIYI OTOMATİK AÇAN KODU SİLDİK!
        // Kapı sadece ElevatorButton scriptinden açılacak.
        if (enemies.Count == 0)
        {
            Debug.Log("Tüm düşmanlar öldü! Asansör butonla açılabilir.");
        }
    }
}