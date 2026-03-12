using System;
using System.Collections;
using UnityEngine;

public class PanelUtils : MonoBehaviour
{
    public static PanelUtils Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //
    public static void ScaleToOne(Transform panel, Action onEnd)
    {
        Instance.StartCoroutine(ScaleCoroutine(panel, Vector3.one, 1f, onEnd));
    }

    public static void ScaleToOne(Transform panel, float duration, Action onEnd)
    {
        Instance.StartCoroutine(ScaleCoroutine(panel, Vector3.one, duration, onEnd));
    }

    //
    public static void ScaleToZero(Transform panel, Action onEnd)
    {
        Instance.StartCoroutine(ScaleCoroutine(panel, Vector3.zero, 1f, onEnd));
    }

    public static void ScaleToZero(Transform panel, float duration, Action onEnd)
    {
        Instance.StartCoroutine(ScaleCoroutine(panel, Vector3.one, duration, onEnd));
    }

    //
    public static void ScaleTo(Transform panel, Vector3 desiredScale, Action onEnd)
    {
        Instance.StartCoroutine(ScaleCoroutine(panel, desiredScale, 1f, onEnd));
    }

    public static void ScaleTo(Transform panel, Vector3 desiredScale, float duration, Action onEnd)
    {
        Instance.StartCoroutine(ScaleCoroutine(panel, desiredScale, duration, onEnd));
    }

    public static IEnumerator ScaleCoroutine(Transform panel, Vector3 desiredScale, float duration, Action onEnd)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            desiredScale.x = Mathf.Lerp(desiredScale.x, 1f, (elapsedTime / duration));
            desiredScale.y = Mathf.Lerp(desiredScale.y, 1f, (elapsedTime / duration));
            desiredScale.z = Mathf.Lerp(desiredScale.z, 1f, (elapsedTime / duration));

            panel.localScale = desiredScale;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final scale is exactly 1
        desiredScale.x = 1f;
        desiredScale.y = 1f;
        desiredScale.z = 1f;
        panel.localScale = desiredScale;
        
        onEnd?.Invoke();
    }
}
