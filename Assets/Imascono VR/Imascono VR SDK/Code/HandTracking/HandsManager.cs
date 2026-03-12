using ImasconoVR;
using UnityEngine;

[ExecuteAlways]
public class HandsManager : MonoBehaviour
{

    public static HandsManager instance;

    public HandController leftHand, rightHand;

    public GameObject handPoseLPrefab,handPoseRPrefab;

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Multiple instances of HandsManager found. Destroying the new instance."); //Via VRUtils
        }

        instance = this;


        FindReferences();
    }

    void Update()
    {
        if (!Application.isPlaying)
        {
            if (instance == null)
            {
                instance = this;
            }

            if (leftHand == null || rightHand == null)
            {
                FindReferences();
                return;
            }

        }
    }

    public void FindReferences()
    {
        HandController[] hands = GetComponentsInChildren<HandController>();
        leftHand = hands[0].CompareTag("HandRight") ? hands[1] : hands[0];
        rightHand = hands[0].CompareTag("HandRight") ? hands[0] : hands[1];
    }
}
