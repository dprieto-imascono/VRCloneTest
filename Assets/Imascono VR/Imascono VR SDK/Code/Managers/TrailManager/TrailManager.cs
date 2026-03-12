using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TrailManager : MonoBehaviour
{
    private NavMeshAgent nav;
    public Transform focus;
    private LineRenderer Line;
    private Renderer material;
    private Transform camara;



    // Use this for initialization
    void Start()
    {
        Line = GetComponentInChildren<LineRenderer>();

        //General.asistido = true;
        nav = GetComponent<NavMeshAgent>();
        material = Line.GetComponent<Renderer>();
        camara = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        nav.SetDestination(focus.transform.position);
        transform.position = new Vector3(camara.position.x, 0, camara.position.z);
        Line.positionCount = nav.path.corners.Length;
        float offset = Time.time * 1.75f;
        material.material.SetTextureOffset("_MainTex", new Vector2(-offset, 0));
        for (int i = 0; i < nav.path.corners.Length; i++)
        {
            //Debug.DrawLine(nav.path.corners[i], nav.path.corners[i + 1], Color.red);
            Line.SetPosition(i, nav.path.corners[i]);
        }

    }
}