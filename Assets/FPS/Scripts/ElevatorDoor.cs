using UnityEngine;

public class ElevatorDoor : MonoBehaviour
{
    public Vector3 openOffset = new Vector3(-2, 0, 0); // Sola açılır, sağa açılacaksa pozitif yap
    public float openSpeed = 2f;
    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen = false;
    private bool isMoving = false;

    [Header("Kapı açılınca aktifleşecek ışık")]
    public GameObject blinkingLightObj; // Inspector’dan ata (asansörün child ışık objesi)

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + openOffset;
        // Işık varsa ve aktifse, başta kapalı yap
        if (blinkingLightObj != null)
            blinkingLightObj.SetActive(false);
    }

    void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, openPos, openSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, openPos) < 0.01f)
                isMoving = false;
        }
    }

    public void OpenDoor()
    {
        isOpen = true;
        isMoving = true;

        // Kapı açılınca ışığı aç
        if (blinkingLightObj != null)
            blinkingLightObj.SetActive(true);
    }
}