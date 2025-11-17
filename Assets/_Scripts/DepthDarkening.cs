using UnityEngine;

public class DepthDarkener_NoShader : MonoBehaviour
{
    public float minBrightness = 0.3f;   // darkest when very close or behind camera
    public float maxBrightness = 1.0f;   // brightest when far away
    public float fadeStart = 0.5f;       // distance where fading begins
    public float fadeEnd = 20f;          // full brightness distance

    private Color[] originalColors;

    void Start()
    {
        // Cache original colors so we don't overwrite permanently
        Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material.HasProperty("_Color"))
                originalColors[i] = renderers[i].material.color;
            else
                originalColors[i] = Color.white;
        }
    }

    void LateUpdate()
    {
        Renderer[] renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        Vector3 camPos = transform.position;
        Vector3 camForward = transform.forward;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer rend = renderers[i];
            Material mat = rend.material;

            if (!mat.HasProperty("_Color")) 
                continue;

            Vector3 toObj = rend.transform.position - camPos;

            // Signed depth: >0 = in front, <0 = behind
            float depth = Vector3.Dot(toObj, camForward);

            float brightness;

            if (depth <= 0)
            {
                // Behind camera: dark
                brightness = minBrightness;
            }
            else
            {
                // In front: map distance to brightness
                float t = Mathf.InverseLerp(fadeStart, fadeEnd, depth);
                brightness = Mathf.Lerp(minBrightness, maxBrightness, t);
            }

            // Apply brightness to original color
            Color baseCol = originalColors[i];
            mat.color = baseCol * brightness;
        }
    }
}
