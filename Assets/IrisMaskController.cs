using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class IrisMaskController : MonoBehaviour
{
    public IrisMaskController iris;

    [Header("Paramètres")]
    [Range(0f, 2f)] public float radius = 0.6f;
    [Range(0f, 0.5f)] public float softness = 0.02f;
    public Color outsideColor = Color.black;

    [Header("Iris Pause")]
    public float pauseRadius = 0.2f; // Radius où il fait une pause
    public float pauseDuration = 1f; // Durée de la pause en secondes

    private Material _mat;
    private Graphic _g;
    private static readonly int _RadiusID   = Shader.PropertyToID("_Radius");
    private static readonly int _SoftID     = Shader.PropertyToID("_Softness");
    private static readonly int _CenterID   = Shader.PropertyToID("_Center");
    private static readonly int _ColorID    = Shader.PropertyToID("_Color");
    private static readonly int _AspectID   = Shader.PropertyToID("_Aspect");

    void Awake()
    {
        _g = GetComponent<Graphic>();
        // Duplique le material pour ne pas modifier l’asset original
        _mat = new Material(_g.material);
        _g.material = _mat;
    }

    void Update()
    {
        // Aspect pour un vrai cercle : width/height
        float aspect = (float)Screen.width / Screen.height;
        _mat.SetFloat(_AspectID, aspect);
        _mat.SetFloat(_RadiusID, radius);
        _mat.SetFloat(_SoftID, softness);
        _mat.SetColor(_ColorID, outsideColor);

        // Centre du cercle en UV (0..1)
        Vector2 center = new Vector2(0.5f, 0.5f);
        _mat.SetVector(_CenterID, new Vector4(center.x, center.y, 0, 0));
    }

    // --- API Animation ---
    public void CloseIris(float duration = 1.2f, float endRadius = 0.0f)  // se referme avec pause
    {
        StopAllCoroutines();
        StartCoroutine(CloseIrisCoroutine(duration, endRadius));
    }

    public void OpenIris(float duration = 0.6f, float endRadius = 1.2f)   // s’ouvre, on voit tout
    {
        StopAllCoroutines();
        StartCoroutine(AnimateRadius(radius, endRadius, duration));
    }

    private System.Collections.IEnumerator CloseIrisCoroutine(float duration, float endRadius)
    {
        // Première partie : referme jusqu'au radius intermédiaire
        yield return AnimateRadius(radius, pauseRadius, duration / 2f);

        // Pause
        yield return new WaitForSeconds(pauseDuration);

        // Deuxième partie : referme complètement
        yield return AnimateRadius(pauseRadius, endRadius, duration / 2f);
    }

    private System.Collections.IEnumerator AnimateRadius(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duration);
            radius = Mathf.Lerp(from, to, k);
            yield return null;
        }
        radius = to;
    }
}
