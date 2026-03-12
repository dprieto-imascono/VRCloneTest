using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{
    public static Fade Instance;
    [HideInInspector]
    public GameObject fadePrefab;
    public Color colorFade;

    [Header("References")]
    [Tooltip("The one that hides the panel")]
    public Image fadeImg;

    [SerializeField]
    [Tooltip("Time for fade in secs")]
    private float timeFade;

    [HideInInspector]
    public bool isCompletelyFaded = false;
    [HideInInspector]
    public bool isfading = false;

    public bool startFaded = false;
    public float desiredStartAlpha;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(Instance.gameObject);
        }

        Instance = this;

        GameObject fadeObj = Instantiate(fadePrefab, Camera.main.transform);
        fadeObj.transform.localPosition = new Vector3(0,0,0.1f);

        fadeImg = fadeObj.transform.GetChild(0).GetComponent<Image>();
        fadeImg.color = new Color (colorFade.r, colorFade.r, colorFade.b, startFaded? desiredStartAlpha : 0);
    }

    #region ChangeScene

    public void StartFade(Action onMiddleFade = null)
    {
        isfading = true;

        StopAllCoroutines();

        StartCoroutine(FadeToCoroutine(1, timeFade, onMiddleFade));
    }

    public void EndFade(Action onEndFade = null)
    {
        StartCoroutine(FadeToCoroutine(0, timeFade, onEndFade));
    }

    /// <summary>
    /// Fades to a specific alpha value over a specified duration.
    /// </summary>
    /// <param name="alphaDesired"> The alpha you want to have </param>
    /// <param name="secs"> The time that takes</param>
    /// <param name="onEnd"> Callback to </param>
    public void FadeTo(float alphaDesired, float secs, Action onEnd = null)
    {
        StopAllCoroutines();
        StartCoroutine(FadeToCoroutine(alphaDesired, secs, onEnd));
    }

    private IEnumerator FadeToCoroutine(float to, float secs, Action onEnd)
    {
        float elapsedTime = 0f;
        float startAlpha = fadeImg.color.a;

        while (elapsedTime < secs)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, to, elapsedTime / secs);
            fadeImg.color = new Color(fadeImg.color.r, fadeImg.color.g, fadeImg.color.b, newAlpha);
            yield return null;
        }

        fadeImg.color = new Color(fadeImg.color.r, fadeImg.color.g, fadeImg.color.b, to);
        onEnd?.Invoke();
    }
    
    #endregion

}