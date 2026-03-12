using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ImasconoVR
{
    public class Finger : MonoBehaviour
    {
        public HandController hand;

        private void Awake() {
            hand = GetComponentInParent<HandController>(true);
        }
    }

}