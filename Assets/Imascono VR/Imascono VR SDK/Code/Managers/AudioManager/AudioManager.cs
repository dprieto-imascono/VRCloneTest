using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace ImasconoVR
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        public AudioSource audioVoiceOver;
        public AudioSource audioSFX;

        public bool isPlaying;

        private void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(this.gameObject);
                return;
            }

            Instance = this;
        }

        #region SFX
        public void PlayAudioSFX(AudioClip clip)
        {
            audioSFX.clip = clip;
            audioSFX.Play();
        }


        #endregion

        public void SetAndPlayAudio(string audioId, Action postAudio = null, float speed = 1)
        {
            AudioClip clip = Store.Instance.GetAudio(audioId);

            if (!clip) return;

            audioVoiceOver.clip = clip;

            PlayAudio(postAudio);
        }

        public void SetAndPlayAudio(AudioClip audio, float volume = 1)
        {
            if (!audio) return;

            audioVoiceOver.clip = audio;
            audioVoiceOver.volume = volume;

            PlayAudio();
        }

        public void PlayAudio(Action action = null)
        {
            audioVoiceOver.Play();
            isPlaying = true;

            StartCoroutine(WaitUntilAudioEnd(action));
        }

        IEnumerator WaitUntilAudioEnd(Action action)
        {
            yield return new WaitForSeconds(audioVoiceOver.clip.length * 0.95f);

            do
            {
                yield return null;

            } while (audioVoiceOver.isPlaying);

            isPlaying = false;
            

            action?.Invoke();
        }

        public bool IsPlaying => audioVoiceOver.isPlaying;
    }

}