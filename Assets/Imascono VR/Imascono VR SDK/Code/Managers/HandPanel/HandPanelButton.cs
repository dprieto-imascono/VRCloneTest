using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HandPanelButton : HandPanel
{
    [SerializeField]
    List<Button> checks;

    int currentStep = 0;

    public override void NextStep()
    {
        if (checks.Count == 0) return;

        checks[currentStep].interactable = false;

        currentStep++;
    }

    public override void ResetPanel()
    {
        foreach(Button check in checks)
        {
            check.interactable = false;
        }
    }

}
