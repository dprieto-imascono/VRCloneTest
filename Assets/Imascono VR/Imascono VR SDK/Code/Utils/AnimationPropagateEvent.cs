using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationPropagateEvent : MonoBehaviour
{
    [Serializable]
    public class ButtonClickedEvent : UnityEvent { }

    public List<ButtonClickedEvent> events = new List<ButtonClickedEvent>();

    int counter = 0;

    /// <summary>
    /// Triggers the next event in the list.
    /// </summary>
    public void LaunchTrigger()
    {
        if(counter > events.Count - 1)
        {
            Debug.LogWarning("No more events to trigger.");
            return;
        }

        events[counter].Invoke();
        counter++;
    }
}
