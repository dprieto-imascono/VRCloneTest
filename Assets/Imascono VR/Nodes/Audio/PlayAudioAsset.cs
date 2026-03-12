using UnityEngine;
using Unity.VisualScripting;
using ImasconoVR;
using System.Collections;

[IncludeInSettings(true)]
[UnitTitle("Play Audio (Asset)")]
[UnitSubtitle("Play the provided audio")]
[UnitCategory("ImasconoVR/Audio")]
public class PlayAudioAsset : Unit
{
    [DoNotSerialize] 
    public ControlInput inputTrigger;
    
    [DoNotSerialize] 
    public ValueInput audioSource; // Input for the object to check
    [DoNotSerialize] 
    public ValueInput volume; // Input for the desired position

    
    [DoNotSerialize] 
    public ControlOutput onAudioEnd;
    [DoNotSerialize] 
    public ControlOutput audioPlaying;

    bool audioStarted= false;

    protected override void Definition()
    {
        inputTrigger = ControlInputCoroutine("inputTrigger", Audio);

        audioSource = ValueInput<AudioClip>("audioSource", null);
        volume = ValueInput<float>("volume", 1f);

        onAudioEnd = ControlOutput("onAudioEnd");
    }

    private IEnumerator Audio (Flow flow)
    {

        AudioManager.Instance.SetAndPlayAudio(flow.GetValue<AudioClip>(audioSource), flow.GetValue<float>(volume));

        audioStarted = true;

        while(AudioManager.Instance.IsPlaying)
        {
            yield return null;
        }

        yield return onAudioEnd;
    }

    
}