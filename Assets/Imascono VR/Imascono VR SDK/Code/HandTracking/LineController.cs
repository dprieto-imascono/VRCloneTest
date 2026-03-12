using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LineController : MonoBehaviour {
    public static LineController Instance;

    public LineRenderer lineRendererGrab;
    public LineRenderer lineRendererOuter;

    // Start is called before the first frame update
    void Start () {

        if(Instance != null)
        {
            DestroyImmediate(this.gameObject);
            return;
        }

        Instance = this;
    }

    public void lineRendererFocus (Vector3 initial, Vector3 end) {

        lineRendererGrab.enabled = true;

        lineRendererGrab.SetPosition(0, initial);
        lineRendererGrab.SetPosition(1, end);
    }

    public void lineOuterRender (Vector3 initial, Vector3 end)
    {
        lineRendererOuter.enabled = true;

        lineRendererOuter.SetPosition(0, initial);
        lineRendererOuter.SetPosition(1, end);
    }

    public void TurnOffLineRenderer () {
        // lineRendererGrab.transform.localScale = new Vector3 (0, 0, 0);
        lineRendererGrab.enabled = false;
        lineRendererOuter.enabled = false;
    }
}