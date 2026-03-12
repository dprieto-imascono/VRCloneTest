using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Video;

public class PlaneGreenManager : MonoBehaviour
{
    public static PlaneGreenManager Instance;

    [Serializable]
    public class ButtonClickedEvent : UnityEvent { }

    public ButtonClickedEvent OnEnd;

    public GameObject placeHolder;

    VideoPlayer video;

    public float fadeSpeed;

    public bool fadeOut;

    // Start is called before the first frame update
    void Awake()
    {
        video = GetComponent<VideoPlayer>();
        video.Prepare();
    }

    public void StartVideo(bool fadeIn = false, bool fadeOut = false)
    {
        GetComponent<MeshRenderer>().enabled = true;
        placeHolder.SetActive(false);

        video.Play();

        this.fadeOut = fadeOut;

        if (fadeIn)
            StartCoroutine(FadeIn());

        Invoke(nameof(SetEndVideo), 1);
    }

    private void SetEndVideo()
    {
        if (fadeOut)
            StartCoroutine(StartFadeOut((float)video.clip.length * 0.9f));

        video.loopPointReached += OnEndVideo;
    }


    IEnumerator StartFadeOut(float secs)
    {
        yield return new WaitForSeconds(secs);

        StartCoroutine(FadeOut());
    }

    public void OnEndVideo(VideoPlayer video)
    {

        OnEnd.Invoke();
        transform.parent.parent.gameObject.SetActive(false);

        gameObject.SetActive(false);
    }

    IEnumerator FadeIn()
    {

        Material mat = GetComponent<MeshRenderer>().material;


        float alpha = 0;
        do
        {
            alpha = Mathf.MoveTowards(alpha, 1, Time.deltaTime * fadeSpeed);

            mat.SetFloat("_alphaMultiplier", alpha);

            yield return null;

        } while (alpha < 0.99f);

        mat.SetFloat("_alphaMultiplier", 1);

    }

    IEnumerator FadeOut()
    {
        Material mat = GetComponent<MeshRenderer>().material;

        Debug.Log(mat);

        float alpha = 1;
        do
        {
            alpha = Mathf.MoveTowards(alpha, 0, Time.deltaTime * fadeSpeed);

            mat.SetFloat("_alphaMultiplier", alpha);

            yield return null;

        } while (alpha > 0f);

        mat.SetFloat("_alphaMultiplier", 0);
    }
}
