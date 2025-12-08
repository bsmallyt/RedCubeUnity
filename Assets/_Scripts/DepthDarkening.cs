using UnityEngine;

public class DepthDarkener_NoShader : MonoBehaviour
{
    [Header("Depth Fade Distances")]
    public float fadeStart = 0.5f;   // distance where fade begins
    public float fadeEnd = 20f;      // distance where fade ends

    [Header("Contrast Control")]
    [Tooltip("Lower = stronger contrast. 1 = linear. 0.5 = high contrast.")]
    public float contrastPower = 0.6f;

    [Header("Layer & Colors")]
    public string targetLayerName = "ground";  // Only affect objects on this layer
    [Tooltip("Hex colors")]
    public string nearColorHex = "#231709";  // near color
    public string farColorHex = "#9A7B4F";   // far color

    private Color nearColor;
    private Color farColor;
    private Renderer[] renderers;
    private int targetLayer;

    void Start()
    {
        // Convert hex strings to Colors
        if (!ColorUtility.TryParseHtmlString(nearColorHex, out nearColor))
            nearColor = Color.red;

        if (!ColorUtility.TryParseHtmlString(farColorHex, out farColor))
            farColor = Color.blue;

        // Get target layer index
        targetLayer = LayerMask.NameToLayer(targetLayerName);

        // Cache all renderers
        renderers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
    }

    void LateUpdate()
    {
        Vector3 camPos = transform.position;
        Vector3 camForward = transform.forward;

        foreach (var rend in renderers)
        {
            // Skip objects not on the target layer
            if (rend.gameObject.layer != targetLayer)
                continue;

            Material mat = rend.material;
            if (!mat.HasProperty("_Color"))
                continue;

            Vector3 toObj = rend.transform.position - camPos;

            // Depth = distance in front/behind camera
            float depth = Vector3.Dot(toObj, camForward);

            if (depth <= 0)
            {
                // Behind camera → use nearColor
                mat.color = nearColor;
            }
            else
            {
                // Map depth to 0–1 range
                float t = Mathf.InverseLerp(fadeStart, fadeEnd, depth);

                // Apply contrast curve
                t = Mathf.Pow(t, contrastPower);

                // Lerp between nearColor and farColor
                mat.color = Color.Lerp(nearColor, farColor, t);
            }
        }
    }
}
