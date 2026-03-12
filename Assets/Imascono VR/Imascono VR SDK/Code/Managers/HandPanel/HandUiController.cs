using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandUiController : MonoBehaviour
{
    public static HandUiController Instance;

    [SerializeField]
    List<HandPanel> panels;

    HandPanel currentPanel;
    public int currentPanelIndex = 0;

    public GameObject tutorialPanel;
    
    private void Awake()
    {
        if(Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;

        }


        currentPanel = panels[0];

    }

    public void NewPanel(int newIndex = -1)
    {
        currentPanel.gameObject.SetActive(false);

        currentPanel.ResetPanel();


        if (newIndex >= 0)
        {
            currentPanelIndex = newIndex;
        }
        else
        {
            currentPanelIndex += 1;
        }

        currentPanel = panels[currentPanelIndex];
        currentPanel.gameObject.SetActive(true);
    }

    public void NextStep()
    {
        currentPanel.NextStep();
    }

    public void HidePanel()
    {
        if (currentPanel == null) return;

        currentPanel.gameObject.SetActive(false);
    }

    public void ShowPanel()
    {
        currentPanel.gameObject.SetActive(true);
    }

    public void SetTutorialPanel(bool state)
    {
        tutorialPanel.SetActive(state);
    }

}
