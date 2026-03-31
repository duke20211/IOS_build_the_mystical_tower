using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.PostProcessing;

public class ScreamerController : MonoBehaviour
{
    public GameObject screenScreamer;
    private Transform camTransform;
    private Vector3 originalPos;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.2f;
    private float dampingSpeed = 1.0f;
    public float minInterval = 120f;
    public float maxInterval = 420f;
    public AudioClip heartbeatSound, screamSound;
    public AudioSource audioSource;
    public PostProcessVolume volume;
    private ColorGrading color;
    private Grain grain;
    private ChromaticAberration chromatic;
    private LensDistortion lens;
    private MotionBlur motion;
    public float minEffectDuration = 4f;
    public float maxEffectDuration = 8f;
    [Range(0f, 1f)]
    public float fullGlitchChance = 0.2f;
    private Coroutine currentEffectCoroutine;
    private void Start()
    {
        InitVolume();
        StartCoroutine(ScreamerRoutine());
    }
    void InitVolume()
    {
        volume.profile.TryGetSettings(out color);
        volume.profile.TryGetSettings(out grain);
        volume.profile.TryGetSettings(out chromatic);
        volume.profile.TryGetSettings(out motion);
        volume.profile.TryGetSettings(out lens);
        SetEffectValues(-10f, 0.25f, 0f, 270f, 10, 0f);
    }
    IEnumerator ScreamerRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);
            TriggerScreamer();
        }
    }
    public void TriggerScreamer()
    {
        if (currentEffectCoroutine != null)
        StopCoroutine(currentEffectCoroutine);
        currentEffectCoroutine = StartCoroutine(ScreamerEffect());
    }
    public void TriggerTotalGlitch()
    {
        if (currentEffectCoroutine != null)
        StopCoroutine(currentEffectCoroutine);
        currentEffectCoroutine = StartCoroutine(ScreamerEffect(true));
    }
    IEnumerator ScreamerEffect(bool forceFullGlitch = false)
    {
        float duration = Random.Range(minEffectDuration, maxEffectDuration);

        bool fullGlitch = forceFullGlitch || (Random.value < fullGlitchChance);
        if (!audioSource.isPlaying && heartbeatSound != null)
        {
            audioSource.clip = heartbeatSound;
            audioSource.Play();
        }
        if (fullGlitch)
        {
            FindObjectOfType<cmera>().TriggerShake(duration, 0.1f);
        }
        else
        {
            FindObjectOfType<cmera>().TriggerShake(duration, 0.05f);
        }
        if(FindObjectOfType<rifle>().nowWepon == null)
        {
            FindObjectOfType<player>().torch.SetActive(false);
        }
        if (fullGlitch)
        {
            yield return StartCoroutine(EnableEffectsSmooth(-100f, 1f, 1f, 360f, 32, -60f));
        }
        else
        {
            int pattern = Random.Range(0, 4);
            switch (pattern)
            {
                case 0:
                    yield return StartCoroutine(EnableEffectsSmooth(-100f, 1f, 1f, 360f, 32, 0f)); break;
                case 1:
                    yield return StartCoroutine(EnableEffectsSmooth(-10f, 0.25f, 1f, 360f, 32, 0f)); break;
                case 2:
                    yield return StartCoroutine(EnableEffectsSmooth(-100f, 1f, 0f, 270f, 10, -30f)); break;
                case 3:
                    yield return StartCoroutine(EnableEffectsSmooth(-10f, 0.7f, 1f, 300f, 16, 0f)); break;
            }
        }
        yield return new WaitForSeconds(duration);
        yield return StartCoroutine(DisableEffectsSmooth());
        audioSource.Stop();
        FindObjectOfType<player>().torch.SetActive(true);
    }
    IEnumerator EnableEffectsSmooth(float tempTarget, float grainTarget, float chromaTarget,
        float motionTarget, int sampleTarget, float lensTarget)
    {
        float time = 0f;
        float duration = 1.2f;
        float tempStart = color.temperature.value;
        float grainStart = grain.intensity.value;
        float chromaStart = chromatic.intensity.value;
        float motionStart = motion.shutterAngle.value;
        float lensStart = lens.intensity.value;

        while (time < duration)
        {
            float t = time / duration;
            SetEffectValues(
                Mathf.Lerp(tempStart, tempTarget, t),
                Mathf.Lerp(grainStart, grainTarget, t),
                Mathf.Lerp(chromaStart, chromaTarget, t),
                Mathf.Lerp(motionStart, motionTarget, t),
                Mathf.RoundToInt(Mathf.Lerp(motion.sampleCount.value, sampleTarget, t)),
                Mathf.Lerp(lensStart, lensTarget, t)
            );
            time += Time.deltaTime;
            yield return null;
        }
        SetEffectValues(tempTarget, grainTarget, chromaTarget, motionTarget, sampleTarget, lensTarget);
    }
    IEnumerator DisableEffectsSmooth()
    {
        yield return StartCoroutine(EnableEffectsSmooth(-10f, 0.25f, 0f, 270f, 10, 0f));
    }
    void SetEffectValues(float temp, float grainVal, float chromaVal, float motionVal, int samples, float lensVal)
    {
        color.temperature.value = temp;
        grain.intensity.value = grainVal;
        chromatic.intensity.value = chromaVal;
        motion.shutterAngle.value = motionVal;
        motion.sampleCount.value = samples;
        lens.intensity.value = lensVal;
    }
    public void activeScreenScreamer()
    {
        screenScreamer.SetActive(true);
        audioSource.clip = screamSound;
        audioSource.Play();
        StartCoroutine(unActiveScreenScreamer());
    }
    public IEnumerator unActiveScreenScreamer()
    {
        yield return new WaitForSeconds(1);
        screenScreamer.SetActive(false);
        audioSource.Stop();
    }
}
