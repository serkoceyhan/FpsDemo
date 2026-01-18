using UnityEngine;
using UnityEngine.UI; // UI için
using TMPro; // TMP için
using UnityEngine.SceneManagement; // Sahne yeniden yükleme için

public class PlayerDeathUI : MonoBehaviour
{
    public Image fadeImage;                // Inspector: Arka plan siyah image
    public TextMeshProUGUI deathText;      // Inspector: "Karakter öldü" yazısı
    public Button retryButton;             // Inspector: "Yeniden Oyna" butonu
    public float fadeSpeed = 1.5f;

    private bool isFading = false;
    private float fadeAmount = 0f;

    void Awake()
    {
        // Buton listener'ı ekle
        if (retryButton != null)
            retryButton.onClick.AddListener(RestartLevel);

        // Başta kapalı yap
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
        if (deathText != null) deathText.gameObject.SetActive(false);
        if (retryButton != null) retryButton.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isFading && fadeImage != null)
        {
            fadeAmount += Time.deltaTime * fadeSpeed;
            Color c = fadeImage.color;
            c.a = Mathf.Clamp01(fadeAmount);
            fadeImage.color = c;

            if (fadeAmount >= 1f)
            {
                if (deathText != null) deathText.gameObject.SetActive(true);
                if (retryButton != null) retryButton.gameObject.SetActive(true);

                // Mouse imlecini göster
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                isFading = false;
            }
        }
    }

    public void ShowDeathScreen()
    {
        fadeAmount = 0f;
        isFading = true;

        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
        if (deathText != null) deathText.gameObject.SetActive(false);
        if (retryButton != null) retryButton.gameObject.SetActive(false);
    }

    public void RestartLevel()
    {
        // Mouse'u tekrar kilitle ve gizle
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // Sahneyi yeniden başlat
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
