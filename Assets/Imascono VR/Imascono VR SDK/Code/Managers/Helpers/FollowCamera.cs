using UnityEngine;

namespace ImasconoVR
{
    /// <summary>
    /// Will make the object follow the camera position and rotation based on specified axes.
    /// </summary>
    public class FollowCamera : MonoBehaviour
    {
        Transform cameraTransform;

        [Header("Position Axis")]
        [SerializeField]
        bool posX;
        [SerializeField]
        bool posY;
        [SerializeField]
        bool posZ;

        [Header("Rotation Axis")]
        [SerializeField]
        bool rotX;
        [SerializeField]
        bool rotY;
        [SerializeField]
        bool rotZ;

        [Header("Follow Point")]
        [SerializeField]
        Transform followPoint;

        [Header("Stop")]
        [SerializeField]
        bool stopInFirstFrame;

        // Start is called before the first frame update
        void Start()
        {
            if(!Camera.main)
            {
                Debug.LogError("[VR SDK] FollowCamera: There is no camera in the scene.");
                return;
            }

            // Use the main camera if no follow point is specified
            cameraTransform = followPoint != null ? followPoint : Camera.main.transform;

            // Set initial position
            transform.position = new Vector3(
                posX ? cameraTransform.position.x : transform.position.x,
                posY ? cameraTransform.position.y : transform.position.y,
                posZ ? cameraTransform.position.z : transform.position.z);

            // Set initial rotation
            transform.rotation = Quaternion.Euler(
                rotX ? cameraTransform.rotation.eulerAngles.x : transform.rotation.eulerAngles.x,
                rotY ? cameraTransform.rotation.eulerAngles.y : transform.rotation.eulerAngles.y,
                rotZ ? cameraTransform.rotation.eulerAngles.z : transform.rotation.eulerAngles.z);


            if (stopInFirstFrame)
            {
                enabled = false;
            }
        }

        // Update is called once per frame
        void Update()
        {
            // Update position based on specified axes
            transform.position = new Vector3(
                posX ? cameraTransform.position.x : transform.position.x,
                posY ? cameraTransform.position.y : transform.position.y,
                posZ ? cameraTransform.position.z : transform.position.z);

            // Update rotation based on specified axes
            transform.rotation = Quaternion.Euler(
                rotX ? cameraTransform.rotation.eulerAngles.x : transform.rotation.eulerAngles.x,
                rotY ? cameraTransform.rotation.eulerAngles.y : transform.rotation.eulerAngles.y,
                rotZ ? cameraTransform.rotation.eulerAngles.z : transform.rotation.eulerAngles.z);
        }
    }
}