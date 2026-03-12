using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ImasconoVR
{

    public class ChestPosition : MonoBehaviour
    {
        public float distanceToCamera;

        new Transform camera;

        private void Start()
        {
            camera = Camera.main.transform;
        }
        // Update is called once per frame
        void Update()
        {
            Vector3 position = camera.position;
            transform.position = position - (Vector3.up * distanceToCamera);

            Vector3 fwd = camera.forward;
            fwd.y = 0;
            transform.forward = fwd.normalized;

        }
    }

}