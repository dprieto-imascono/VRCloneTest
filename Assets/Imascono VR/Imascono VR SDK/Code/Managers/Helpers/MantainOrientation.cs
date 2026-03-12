using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MantainOrientation : MonoBehaviour
{
    // Update is called once per frame
    void FixedUpdate()
    {
        transform.forward = Camera.main.transform.forward;
        transform.up = Vector3.up;
    }
}
