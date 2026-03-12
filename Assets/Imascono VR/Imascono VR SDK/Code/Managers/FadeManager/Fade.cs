using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{

    public static Fade Instance;

    [Header("References")]
    [Tooltip("The one that hides the panel")]
    public Image fadeImg;
    [Tooltip("The one that contains the panel")]
    public GameObject titlePanel;
    [Tooltip("The panel that shows the remove headset")]
    public GameObject endPanel;
    [Tooltip("The one that contains the panel")]
    public TextMeshProUGUI titlePanel_text;

    [SerializeField]
    private float fadeSpeed;
    public float secsUntilPanelOn;

    public bool isCompletelyFaded = false;
    public bool isfading = false;

    bool isLastScene = false;

    [Space]
    public LayerMask defaultMask;
    public LayerMask fadeMask;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }
        Instance = this;
    }

    #region In Scene
    public void StartFadeInScene(Action onMiddleFade = null, bool displayTitle = false, string titleText = "")
    {

        if (isfading) return;

        isfading = true;

        titlePanel.SetActive(false);

        fadeImg.color = new Color(
            fadeImg.color.r,
            fadeImg.color.g,
            fadeImg.color.b,
            0);

        StartCoroutine(StartFadeCoroutineInScene(onMiddleFade));
    }

    public void EndFadeInScene(Action onEndFade = null)
    {
        StartCoroutine(EndFadeCoroutineInScene(onEndFade));
    }

    IEnumerator StartFadeCoroutineInScene(Action onMiddleFade)
    {

        Color colorFade;

        while (fadeImg.color.a < 0.99f)
        {
            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a + (fadeSpeed * Time.deltaTime));

            fadeImg.color = colorFade;

            yield return null;
        }

        isCompletelyFaded = true;

        onMiddleFade?.Invoke();
    }


    IEnumerator EndFadeCoroutineInScene(Action onEndFade = null)
    {
        Color colorFade;

        Debug.Log("End Fade");

        while (fadeImg.color.a > 0.01f)
        {
            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a - (fadeSpeed * Time.deltaTime));

            fadeImg.color = colorFade;

            yield return null;
        }


        endPanel.SetActive(false);
        titlePanel.SetActive(false);


        colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                0);

        fadeImg.color = colorFade;

        isCompletelyFaded = false;
        isfading = false;

        onEndFade?.Invoke();
    }

    #endregion

    #region ChangeScene

    public void StartFade(Action onMiddleFade = null, bool displayText = true, string titleText = "")
    {
        isfading = true;

        if (isLastScene)
        {
            endPanel.SetActive(true);
        }
        else
        {
            titlePanel.SetActive(displayText);
            titlePanel_text.transform.parent.parent.gameObject.SetActive(displayText);
            titlePanel_text.text = titleText;
        }

        fadeImg.color = new Color(
            fadeImg.color.r,
            fadeImg.color.g,
            fadeImg.color.b,
            0);

        StartCoroutine(StartFadeCoroutine(displayText, onMiddleFade));
    }

    public void EndFade(Action onEndFade = null)
    {
        StartCoroutine(EndFadeCoroutine(onEndFade));
    }

    public void EndFadeToVideo(Action onEndFade = null)
    {
        StopAllCoroutines();
        StartCoroutine(EndFadeCoroutine(onEndFade, true));
    }

    IEnumerator StartFadeCoroutine(bool displayText, Action onMiddle = null)
    {
        Color colorFade;

        while (fadeImg.color.a < 0.99f)
        {

            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a + (fadeSpeed * Time.deltaTime));

            fadeImg.color = colorFade;

            yield return null;
        }

        isCompletelyFaded = true;


        GameObject.FindGameObjectWithTag("Player").transform.position = Vector3.zero;

        titlePanel.transform.up = Vector3.up;

        Camera.main.cullingMask = fadeMask;

        yield return new WaitForSeconds(secsUntilPanelOn);

        if (displayText)
        {
            if (isLastScene)
            {
                endPanel.SetActive(true);
                isLastScene = false;
            }
            else
            {
                titlePanel.SetActive(true);
            }
        }

        while (fadeImg.color.a > 0f)
        {
            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a - (fadeSpeed * Time.deltaTime));

            fadeImg.color = colorFade;

            yield return null;
        }

        onMiddle?.Invoke();
    }

    IEnumerator EndFadeCoroutine(Action onEndFade, bool toVideo = false)
    {
        Color colorFade;

        isCompletelyFaded = false;

        while (fadeImg.color.a < 0.99f)
        {
            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a + (fadeSpeed * Time.deltaTime));

            fadeImg.color = colorFade;

            yield return null;
        }


        titlePanel.SetActive(false);

        if (!toVideo)
        {
            Camera.main.cullingMask = defaultMask;
            Camera.main.clearFlags = CameraClearFlags.Color;
        }

        while (fadeImg.color.a > 0f)
        {
            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a - (fadeSpeed * Time.deltaTime));

            fadeImg.color = colorFade;

            yield return null;
        }

        colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                0);

        fadeImg.color = colorFade;


        isCompletelyFaded = false;
        isfading = false;

        onEndFade?.Invoke();

    }

    #endregion

    public void SetIsLastScene()
    {
        isLastScene = true;
    }

    public IEnumerator FadeForBootstrap(bool displayTitle, string titleText)
    {
        fadeImg.color = new Color(
            fadeImg.color.r,
            fadeImg.color.g,
            fadeImg.color.b,
            1);
        Camera.main.cullingMask = fadeMask;
        titlePanel.SetActive(true);
        if(displayTitle)
        {
            titlePanel_text.transform.parent.parent.gameObject.SetActive(true);
            titlePanel_text.text = titleText;
        }
        Color colorFade;
        while (fadeImg.color.a > 0f)
        {
            colorFade = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                fadeImg.color.a - (fadeSpeed * Time.deltaTime));
            fadeImg.color = colorFade;
            yield return null;
        }
        fadeImg.color = new Color(
                fadeImg.color.r,
                fadeImg.color.g,
                fadeImg.color.b,
                0);
    }
}