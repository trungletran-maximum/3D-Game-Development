using UnityEngine;

public class HealItemGlow : MonoBehaviour
{
    private Material mat;

    public Color glowColor = Color.green;
    public float minIntensity = 1f;
    public float maxIntensity = 3f;
    public float pulseSpeed = 3f;

    void Start()
    {
        mat = GetComponent<Renderer>().material; // clone material riêng
        mat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, t);

        mat.SetColor("_EmissionColor", glowColor * intensity);
    }
}
