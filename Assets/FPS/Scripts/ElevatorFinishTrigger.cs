using UnityEngine;
using UnityEngine.SceneManagement;

public class ElevatorFinishTrigger : MonoBehaviour
{
    public GameObject finishPanel;  // Inspector’dan UI panelini ata
    public float autoLoadDelay = 2f; // Panel açıldıktan sonra otomatik sahne geçişi (isteğe bağlı)
    public string nextSceneName = "Level2"; // Geçilecek sahnenin ismi

    bool playerInside = false;
    bool loading = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !loading)
        {
            playerInside = true;
            if (finishPanel != null)
                finishPanel.SetActive(true);

            // Otomatik yükleme istiyorsan
            Invoke("LoadNextScene", autoLoadDelay);
            loading = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            if (finishPanel != null)
                finishPanel.SetActive(false);

            // Otomatik yüklemeyi iptal et
            CancelInvoke("LoadNextScene");
            loading = false;
        }
    }

    // Eğer panelde bir "devam et" butonu olmasını istiyorsan bu fonksiyonu public yapıp butona bağlayabilirsin:
    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}