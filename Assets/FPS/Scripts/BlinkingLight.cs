using UnityEngine;

public class BlinkingLight : MonoBehaviour
{
    public Light targetLight;     // Inspector’dan ata (ya da otomatik bul)
    public float minIntensity = 0.2f;
    public float maxIntensity = 2f;
    public float blinkSpeed = 2f;

    void Start()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();
    }

    void Update()
    {
        // Sinüs ile yumuşak parlama (yanıp sönme)
        float t = (Mathf.Sin(Time.time * blinkSpeed) + 1f) * 0.5f; // 0-1 arası dalga
        targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
    }
}