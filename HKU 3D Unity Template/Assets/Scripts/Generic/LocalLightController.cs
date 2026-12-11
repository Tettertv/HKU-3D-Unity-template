using UnityEngine;

public class LocalLightController : MonoBehaviour
{
    [Header("Light Settings")]
    [SerializeField] private Light targetLight;

    [SerializeField] private float maxIntensity = 3f;
    [SerializeField] private float lightRange = 5f;

    [Header("Animation")]
    [SerializeField] private bool useAnimation = true;
    [SerializeField] private bool temporaryLight = true;

    [SerializeField] private float duration = 2f;

    [SerializeField]
    private AnimationCurve intensityCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 0f);

    private float elapsedTime;

    private void Awake()
    {
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }

        targetLight.intensity = maxIntensity;
        targetLight.range = lightRange;
    }

    private void Update()
    {
        if (!useAnimation)
        {
            return;
        }

        if (temporaryLight)
        {
            elapsedTime += Time.deltaTime;

            float normalizedTime = Mathf.Clamp01(elapsedTime / duration);

            float intensity = intensityCurve.Evaluate(normalizedTime);

            targetLight.intensity = intensity * maxIntensity;

            if (normalizedTime >= 1f)
            {
                targetLight.intensity = 0f;
                enabled = false;
            }
        }
        else
        {
            float intensity = intensityCurve.Evaluate(Mathf.Repeat(Time.time / duration, 1f));

            targetLight.intensity = intensity * maxIntensity;
        }
    }
}
