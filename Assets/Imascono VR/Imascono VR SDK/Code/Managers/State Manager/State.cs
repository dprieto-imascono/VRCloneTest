using System;
using UnityEngine;

namespace ImasconoVR
{
    [Serializable]
    public class State : MonoBehaviour
    {
        public new string name = "State";
        virtual public void OnEnter() { }

        virtual public void OnUpdate() { }

        virtual public void OnExit()
        {
            StateMachineManager.instance.NextState();
        }

        virtual public void ReceiveClick(GameObject button) { }


    }
}
