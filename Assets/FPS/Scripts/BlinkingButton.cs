using UnityEngine;

public class BlinkingButton : MonoBehaviour
{
    public Renderer rend; // Otomatik bulacak
    public Color color1 = Color.yellow; // İlk renk
    public Color color2 = Color.white;  // İkinci renk
    public float blinkSpeed = 2f;       // Yanıp sönme hızı

    void Start()
    {
        if (rend == null)
            rend = GetComponent<Renderer>();
    }

    void Update()
    {
        if (rend != null)
        {
            float t = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f;
            rend.material.color = Color.Lerp(color1, color2, t);
        }
    }
}