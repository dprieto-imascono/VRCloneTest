using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace ImasconoVR
{
    /// <summary>
    /// AudioManager es un singleton que gestiona la reproducción de efectos de sonido (SFX) y voz en off en un entorno VR.
    /// Se asegura de que los sonidos se reproduzcan en la posición de la cámara principal.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [Tooltip("Fuente de audio utilizada para la voz en off")]
        public AudioSource audioVoiceOver;

        [Tooltip("Fuente de audio utilizada para efectos de sonido (SFX).")]
        public AudioSource audioSFX;

        private bool isPlaying;

        private void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(this.gameObject);
                return;
            }

            Instance = this;
        }

        void Update()
        {
            // Mantiene la posición del AudioManager en la misma ubicación que la cámara principal.
            transform.position = Camera.main.transform.position;
        }
        

        #region SFX
        // <summary>
        /// Reproduce un efecto de sonido en la fuente de audio correspondiente.
        /// </summary>
        /// <param name="clip">Clip de audio a reproducir.</param>
        public void PlayAudioSFX(AudioClip clip)
        {
            audioSFX.clip = clip;
            audioSFX.Play();
        }


        #endregion

        /// <summary>
        /// Asigna un clip de audio por su ID y lo reproduce con una acción opcional al finalizar.
        /// </summary>
        /// <param name="audioId">Identificador del clip de audio en el Store.</param>
        /// <param name="postAudio">Acción a ejecutar después de que termine el audio.</param>
        /// <param name="speed">Velocidad de reproducción del audio (por defecto 1).</param>
        public void SetAndPlayAudio(string audioId, Action postAudio = null, float speed = 1)
        {
            AudioClip clip = Store.Instance.GetAudio(audioId);

            if (!clip) return;

            audioVoiceOver.clip = clip;

            PlayAudio(postAudio);
        }


        /// <summary>
        /// Asigna un clip de audio directamente y lo reproduce con un volumen específico.
        /// </summary>
        /// <param name="audio">Clip de audio a reproducir.</param>
        /// <param name="volume">Volumen de reproducción (por defecto 1).</param>
        public void SetAndPlayAudio(AudioClip audio, float volume = 1)
        {
            if (!audio) return;

            audioVoiceOver.clip = audio;
            audioVoiceOver.volume = volume;

            PlayAudio();
        }


        /// <summary>
        /// Reproduce el clip de voz en off actual y ejecuta una acción al finalizar.
        /// </summary>
        /// <param name="action">Acción a ejecutar tras la finalización del audio.</param>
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

        /// <summary>
        /// Devuelve si el clip de voz en off está en reproducción.
        /// </summary>
        public bool IsPlaying => audioVoiceOver.isPlaying;
    }

}