using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PropagateEvent : MonoBehaviour
{
    [Serializable]
    public class ButtonClickedEvent : UnityEvent { }

    public ButtonClickedEvent AnimationEnd;
    public ButtonClickedEvent SecondaryEvent;

    public void FinishChatAnimation()
    {
        AnimationEnd.Invoke();
        
    }

    public void SecondaryEventAnimation()
    {
        SecondaryEvent.Invoke();

    }
}
