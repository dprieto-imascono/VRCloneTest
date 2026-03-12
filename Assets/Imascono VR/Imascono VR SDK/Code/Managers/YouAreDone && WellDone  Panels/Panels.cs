using System;
using System.Collections;
using UnityEngine;

public class Panels : MonoBehaviour
{
    public static Panels instance;

    [SerializeField]
    Transform parent;

    GameObject wellDonePanel;
    GameObject youAreReady;
    GameObject youAreTooFar;

    [Header("Positions")]
    [Tooltip("Relative to main camera")]
    public Vector3 distance_WellDonePanel;
    public Vector3 distance_YouAreReady;

    [Space]
    [SerializeField]
    [Range(0f, 10f)]
    float timeToDisable;

    private void Awake()
    {
        if (instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }

        instance = this;

        wellDonePanel = transform.GetChild(0).gameObject;
        youAreReady = transform.GetChild(1).gameObject;
        youAreTooFar = transform.GetChild(2).gameObject;

        wellDonePanel.transform.SetParent(parent);
        wellDonePanel.transform.localPosition = distance_WellDonePanel;

        youAreReady.transform.SetParent(parent);
        youAreReady.transform.localPosition = distance_YouAreReady;
    }

    public void SetActive_WellDone(bool status, Action onEnd = null, bool autoEnd = true)
    {
        wellDonePanel.SetActive(status);

        if (status)
        {
            if (autoEnd)
            {
                ControlPanel(wellDonePanel, onEnd);
            }

            if (youAreReady.activeInHierarchy)
            {
                youAreReady.SetActive(false);
            }
        }
    }

    public void SetActive_YouAreReady(bool status, Action onEnd = null, bool autoEnd = true)
    {
        youAreReady.SetActive(status);

        if (status)
        {
            if (autoEnd)
            {
                ControlPanel(youAreReady, onEnd);
            }

            if (wellDonePanel.activeInHierarchy)
            {
                wellDonePanel.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Controls the panel "You Are Too Far"
    /// </summary>
    /// <param name="status"> On/Off </param>
    /// <param name="desiredPosition"> Which position should the panel have?</param>
    public void SetActive_YouAreTooFar(bool status, Vector3 desiredPosition = default(Vector3))
    {
        if (status)
        {
            youAreTooFar.transform.position = desiredPosition;
        }

        youAreTooFar.SetActive(status);
    }

    public void ControlPanel(GameObject panel, Action onEnd)
    {

        panel.SetActive(true);

        StartCoroutine(TurnOffPanel(panel, onEnd));
    }

    IEnumerator TurnOffPanel(GameObject panel, Action onEnd)
    {
        yield return new WaitForSeconds(timeToDisable);

        panel.SetActive(false);

        onEnd?.Invoke();
    }
}