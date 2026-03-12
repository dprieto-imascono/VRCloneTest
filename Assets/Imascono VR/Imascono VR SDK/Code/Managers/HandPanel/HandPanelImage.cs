using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandPanelImage : HandPanel
{
    [SerializeField]
    List<GameObject> checks;

    int currentStep = 0;

    public override void NextStep()
    {
        if (checks.Count == 0 || currentStep >= checks.Count || !checks[currentStep]) return;

        Debug.Log(checks[currentStep]);


        checks[currentStep].SetActive(true);

        currentStep++;
    }
    public override void ResetPanel()
    {
        foreach(GameObject check in checks)
        {
            check.SetActive(false);
        }
    }
}
