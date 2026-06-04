using UnityEngine;
using UnityEngine.UI;

public class FlickerEffect : MonoBehaviour
{
    private Image img;

    [Header("Settings")]
    public float minAlpha = 0.2f;
    public float maxAlpha = 1.0f;
    public float flickerSpeed = 0.05f;

    void Start()
    {
        img = GetComponent<Image>();

        InvokeRepeating("DoFlicker", 0, flickerSpeed);
    }

    void DoFlicker()
    {
        float randomAlpha = Random.Range(minAlpha, maxAlpha);

        Color newColor = img.color;
        newColor.a = randomAlpha;
        img.color = newColor;
    }
}
