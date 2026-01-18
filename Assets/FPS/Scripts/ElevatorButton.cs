using UnityEngine;

public class ElevatorButton : MonoBehaviour
{
    public ElevatorManager elevatorManager; // Inspector’dan at
    public ElevatorDoor elevatorDoor;       // Inspector’dan at
    private bool playerNearby = false;

    void Update()
    {
        // Düşmanlar bitmeden buton hiç çalışmaz!
        if (!elevatorManager.CanOpenElevator()) return;

        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            elevatorDoor.OpenDoor();
            this.enabled = false; // (İsteğe bağlı) butonu devre dışı bırak
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}