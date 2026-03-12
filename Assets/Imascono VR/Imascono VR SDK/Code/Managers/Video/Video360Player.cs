using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

namespace ImasconoVR
{


    public class Video360Player : MonoBehaviour
    {
        public static Video360Player Instance;

        public LayerMask defaultMask;
        public LayerMask videoMask;

        public Material skyboxMaterial;
        public VideoPlayer player;

        [Tooltip("Nombre del archivo de video 360. El video debe estar en Application.persistentDataPath (no requiere permisos).")]
        [SerializeField] private string videoFileName = "videoObra.mp4";

        // Store the RenderTexture reference from the prefab to use later
        private RenderTexture savedRenderTexture = null;

        Action onPlayVideo;
        Action onEndVideo;
        Transform desiredOrientation;

        public bool endFadeWhenEnd;
        private bool videoSkipped;

        double videoDuration;
        float endPercent;
        private bool isExternalVideo = false; // Flag to track if video is from URL/path
        private bool videoErrorLogged = false; // Flag to avoid multiple error logs

        // Start is called before the first frame update
        void Awake()
        {
            Debug.Log("Video360Player: ===== AWAKE INICIADO =====");
            
            if (Instance != null)
            {
                Debug.LogWarning("Video360Player: Instance ya existe, destruyendo duplicado.");
                DestroyImmediate(gameObject);
                return;
            }

            Instance = this;
            Debug.Log("Video360Player: Instance asignado correctamente.");
            
            // CRITICAL: Disable the entire GameObject initially to prevent any automatic initialization
            // We'll enable it only when we actually need to play a video
            gameObject.SetActive(false);
            Debug.LogWarning("Video360Player: GameObject deshabilitado inicialmente. Se habilitará cuando se llame a SetVideoURL() o SetVideoClip().");
            
            // Re-enable immediately but keep VideoPlayer disabled
            gameObject.SetActive(true);

            player = GetComponent<VideoPlayer>();
            
            // Validate critical components
            if (player == null)
            {
                Debug.LogError("Video360Player: VideoPlayer component not found!");
                return;
            }
            
            Debug.Log($"Video360Player: VideoPlayer encontrado. Has clip: {player.clip != null}, Has URL: {!string.IsNullOrEmpty(player.url)}, PlayOnAwake: {player.playOnAwake}");
            
            // Ensure VideoPlayer doesn't auto-play
            player.playOnAwake = false;
            
            // Si hay un VideoClip asignado, limpiarlo (usaremos URL externa en su lugar)
            if (player.clip != null)
            {
                Debug.LogWarning($"Video360Player: VideoPlayer tiene un clip asignado ({player.clip.name}). Limpiándolo para usar URL externa.");
                player.clip = null;
            }
            
            // Si no hay VideoClip, configurar automáticamente la URL externa desde persistentDataPath
            // Esto asegura que el VideoPlayer tenga algo configurado, pero NO se reproducirá automáticamente
            // porque playOnAwake está en false y el VideoPlayer está deshabilitado
            if (player.clip == null)
            {
                string defaultVideoPath = Path.Combine(Application.persistentDataPath, videoFileName);
                string normalizedUrl = NormalizeVideoPath(defaultVideoPath);
                
                Debug.Log($"Video360Player: No hay VideoClip asignado. Configurando URL externa automáticamente.");
                Debug.Log($"Video360Player: Ruta configurada: {defaultVideoPath}");
                Debug.Log($"Video360Player: URL normalizada: {normalizedUrl}");
                
                player.source = VideoSource.Url;
                player.url = normalizedUrl;
                
                // Verificar si el archivo existe
                try
                {
                    if (File.Exists(defaultVideoPath))
                    {
                        Debug.Log($"Video360Player: ✓ Archivo encontrado en: {defaultVideoPath}");
                    }
                    else
                    {
                        Debug.LogWarning($"Video360Player: ⚠ Archivo no encontrado aún en: {defaultVideoPath}");
                        Debug.LogWarning($"Video360Player: El video se cargará cuando se llame a SetVideoURL() o cuando el archivo esté disponible.");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Video360Player: No se pudo verificar el archivo: {e.Message}");
                }
            }
            else if (!string.IsNullOrEmpty(player.url))
            {
                Debug.Log($"Video360Player: VideoPlayer ya tiene una URL asignada: {player.url}");
            }
            
            if (skyboxMaterial == null)
            {
                Debug.LogError("Video360Player: Skybox Material is not assigned! This will cause crashes.");
            }
            else
            {
                Debug.Log("Video360Player: Skybox Material asignado correctamente.");
            }
            
            // CRITICAL: Remove RenderTexture from VideoPlayer to prevent premature initialization
            // This prevents Unity from trying to initialize the RenderTexture before graphics system is ready
            savedRenderTexture = player.targetTexture;
            if (savedRenderTexture != null)
            {
                Debug.LogWarning($"Video360Player: Guardando RenderTexture ({savedRenderTexture.width}x{savedRenderTexture.height}) para asignarlo más tarde. Removiéndolo temporalmente para evitar crash.");
                player.targetTexture = null; // Remove to prevent premature initialization
            }
            else
            {
                Debug.LogWarning("Video360Player: VideoPlayer targetTexture is not set. Intentará cargarse desde Resources cuando sea necesario.");
            }
            
            // CRITICAL: Disable VideoPlayer until explicitly enabled via SetVideoURL/SetVideoClip
            // This prevents automatic initialization that could cause crashes
            player.enabled = false;
            player.playOnAwake = false;
            Debug.LogWarning("Video360Player: VideoPlayer deshabilitado hasta que se llame SetVideoURL() o SetVideoClip()");
            
            Debug.Log("Video360Player: ===== AWAKE COMPLETADO =====");
        }

        /// <summary>
        /// Start se ejecuta después de Awake y antes del primer frame.
        /// Si ya tenemos una URL configurada pero el VideoPlayer está deshabilitado,
        /// llamamos automáticamente a SetVideoURL() para iniciar la reproducción.
        /// </summary>
        void Start()
        {
            Debug.Log("Video360Player: ===== START INICIADO =====");
            
            // Si el VideoPlayer tiene una URL configurada pero está deshabilitado,
            // significa que configuramos la URL en Awake() pero nunca se llamó a SetVideoURL()
            // En este caso, llamamos automáticamente a SetVideoURL() para iniciar la reproducción
            if (player != null && !string.IsNullOrEmpty(player.url) && !player.enabled)
            {
                Debug.Log($"Video360Player: URL ya configurada en Awake() pero VideoPlayer está deshabilitado.");
                Debug.Log($"Video360Player: Iniciando reproducción automática con URL: {player.url}");
                
                // Obtener la URL original (sin el prefijo file:// para pasarla a SetVideoURL)
                string originalUrl = player.url;
                if (originalUrl.StartsWith("file://"))
                {
                    originalUrl = originalUrl.Replace("file://", "");
                }
                
                // Llamar a SetVideoURL() que habilitará el VideoPlayer y comenzará la reproducción
                SetVideoURL(originalUrl);
            }
            else if (player != null && !string.IsNullOrEmpty(player.url) && player.enabled)
            {
                Debug.Log($"Video360Player: VideoPlayer ya está habilitado con URL: {player.url}");
            }
            else if (player != null && string.IsNullOrEmpty(player.url))
            {
                Debug.Log($"Video360Player: No hay URL configurada. Se debe llamar manualmente a SetVideoURL() o SetVideoClip().");
            }
            
            Debug.Log("Video360Player: ===== START COMPLETADO =====");
        }

        public void PrepareVideo(VideoClip video)
        {

            if (video == null) return;
            player.clip = video;
            player.Prepare();

        }

        public void SetVideoClip(
            VideoClip videoClip,
            Transform initialOrientation = null,
            bool displayPanelFade = false,
            string panelFadeText = "",
            Action onEnd = null,
            bool endFadeWhenEnd = true,
            Action onPlay = null,
            float volume = 1,
            RenderTexture rt = null,
            float endPercent = 1
        )
        {
            if (videoClip == null)
            {
                Debug.LogError("No video");
                return;
            }
            ;

            videoSkipped = false;
            isExternalVideo = false;
            videoDuration = videoClip.length;
            this.endPercent = endPercent;

            // Clear URL if previously set
            player.url = null;

            // Validate critical components
            if (player == null)
            {
                Debug.LogError("Video360Player: VideoPlayer is null! Cannot play video.");
                return;
            }
            
            // Enable VideoPlayer if it was disabled
            if (!player.enabled)
            {
                player.enabled = true;
                Debug.Log("Video360Player: VideoPlayer habilitado para reproducir video.");
            }
            
            if (skyboxMaterial == null)
            {
                Debug.LogError("Video360Player: SkyboxMaterial is null! This will cause a crash. Please assign it in the inspector.");
                return;
            }

            // Configure RenderTexture
            RenderTexture targetRT = rt;
            
            // If no RT passed, try to use saved one or load from Resources
            if (targetRT == null)
            {
                // First try to use the saved RenderTexture from prefab
                if (savedRenderTexture != null)
                {
                    targetRT = savedRenderTexture;
                    Debug.Log($"Video360Player: Usando RenderTexture guardado del prefab: {targetRT.width}x{targetRT.height}");
                }
                else
                {
                    Debug.LogWarning("Video360Player: No RenderTexture pasado como parámetro. Intentando cargar desde Resources...");
                    targetRT = Resources.Load<RenderTexture>("360");
                    
                    if (targetRT == null)
                    {
                        Debug.LogError("Video360Player: No se encontró RenderTexture '360' en Resources. Debe pasar un RenderTexture como parámetro.");
                        return;
                    }
                    Debug.Log($"Video360Player: RenderTexture cargado desde Resources: {targetRT.width}x{targetRT.height}");
                }
            }

            // Ensure RenderTexture is created
            if (!targetRT.IsCreated())
            {
                Debug.LogWarning("Video360Player: RenderTexture not created, creating it now...");
                try
                {
                    targetRT.Create();
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Video360Player: Failed to create RenderTexture: {e.Message}");
                    return;
                }
            }

            // Assign to VideoPlayer
            player.targetTexture = targetRT;
            
            // Assign to skybox material
            try
            {
                skyboxMaterial.SetTexture("_MainTex", targetRT);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Video360Player: Failed to set texture on skybox material: {e.Message}");
                return;
            }

            if (player.clip == null)
            {
                player.clip = videoClip;
            }

            player.SetDirectAudioVolume(0, volume);

            this.endFadeWhenEnd = endFadeWhenEnd;
            onEndVideo = onEnd;
            onPlayVideo = onPlay;

            desiredOrientation = initialOrientation;

            RenderSettings.skybox = skyboxMaterial;

            // Prepare the video
            if (!displayPanelFade)
            {
                player.prepareCompleted += OnVideoPrepared;
            }

            try
            {
                player.Prepare();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Video360Player: Error preparing video: {e.Message}");
                return;
            }

            PlayVideo(displayPanelFade, panelFadeText);
        }

        /// <summary>
        /// Carga y reproduce el video 360 desde la ruta predeterminada sin necesidad de especificar parámetros.
        /// Usa Application.persistentDataPath que no requiere permisos especiales.
        /// </summary>
        public void SetVideoURL()
        {
            // Usar Application.persistentDataPath (directorio privado de la app, no requiere permisos)
            string defaultPath = Path.Combine(Application.persistentDataPath, videoFileName);
            SetVideoURL(defaultPath);
        }

        /// <summary>
        /// Carga y reproduce un video 360 desde una URL externa o ruta de archivo local.
        /// Útil para reducir el tamaño de la APK cargando videos desde servidor o almacenamiento externo.
        /// </summary>
        /// <param name="videoUrl">URL completa (http/https) o ruta de archivo local (file:// o ruta absoluta en Android). Si está vacío, usa la ruta predeterminada.</param>
        /// <param name="initialOrientation">Orientación inicial de la cámara</param>
        /// <param name="displayPanelFade">Mostrar panel de fade durante la carga</param>
        /// <param name="panelFadeText">Texto del panel de fade</param>
        /// <param name="onEnd">Callback cuando el video termine</param>
        /// <param name="endFadeWhenEnd">Hacer fade al finalizar el video</param>
        /// <param name="onPlay">Callback cuando el video comience a reproducirse</param>
        /// <param name="volume">Volumen del video (0-1)</param>
        /// <param name="rt">RenderTexture opcional para el video</param>
        /// <param name="endPercent">Porcentaje del video a reproducir (0-1)</param>
        /// <param name="estimatedDuration">Duración estimada en segundos (opcional, se obtendrá automáticamente si es 0)</param>
        public void SetVideoURL(
            string videoUrl,
            Transform initialOrientation = null,
            bool displayPanelFade = false,
            string panelFadeText = "",
            Action onEnd = null,
            bool endFadeWhenEnd = true,
            Action onPlay = null,
            float volume = 1,
            RenderTexture rt = null,
            float endPercent = 1,
            double estimatedDuration = 0
        )
        {
            // Si no se especifica URL, usar la ruta predeterminada en persistentDataPath
            if (string.IsNullOrEmpty(videoUrl))
            {
                videoUrl = Path.Combine(Application.persistentDataPath, videoFileName);
                Debug.Log($"Using default video path: {videoUrl}");
            }

            videoSkipped = false;
            isExternalVideo = true;
            videoErrorLogged = false; // Reset error flag for new video load
            this.endPercent = endPercent;

            // Validate critical components before proceeding
            if (player == null)
            {
                Debug.LogError("Video360Player: VideoPlayer is null! Cannot play video.");
                return;
            }
            
            // Enable VideoPlayer if it was disabled
            if (!player.enabled)
            {
                player.enabled = true;
                Debug.Log("Video360Player: VideoPlayer habilitado para reproducir video.");
            }
            
            if (skyboxMaterial == null)
            {
                Debug.LogError("Video360Player: SkyboxMaterial is null! This will cause a crash. Please assign it in the inspector.");
                return;
            }

            // Clear VideoClip if previously set
            player.clip = null;

            // Set video URL
            player.source = VideoSource.Url;
            
            // Normalize path for Android local files (add file:// prefix if needed)
            string normalizedUrl = NormalizeVideoPath(videoUrl);
            
            // Verify file exists for local paths (before normalization)
            if (normalizedUrl.StartsWith("file://"))
            {
                string localPath = videoUrl; // Use original path without file:// prefix
                Debug.Log($"Video360Player: persistentDataPath = {Application.persistentDataPath}");
                Debug.Log($"Video360Player: Verificando si el archivo existe en: {localPath}");
                
                try
                {
                    if (File.Exists(localPath))
                    {
                        Debug.Log($"Video360Player: ✓ Archivo encontrado: {localPath}");
                    }
                    else
                    {
                        Debug.LogError($"Video360Player: ✗ ARCHIVO NO ENCONTRADO: {localPath}");
                        Debug.LogError($"Video360Player: El video no existe en la ruta especificada.");
                        Debug.LogError($"Video360Player: Verifica que:");
                        string persistentPath = Application.persistentDataPath;
                        Debug.LogError($"Video360Player:   1. El archivo {videoFileName} esté en: {persistentPath}");
                        Debug.LogError($"Video360Player:   2. Para copiar el video, usa: adb push {videoFileName} {persistentPath}/{videoFileName}");
                        Debug.LogError($"Video360Player:   3. La ruta completa debe ser: {persistentPath}/{videoFileName}");
                        Debug.LogError($"Video360Player: Continuando de todas formas, pero el video fallará al cargar...");
                        // No retornamos aquí, dejamos que el VideoPlayer maneje el error
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Video360Player: No se pudo verificar la existencia del archivo: {e.Message}");
                    Debug.LogWarning($"Video360Player: Continuando de todas formas...");
                }
            }
            
            Debug.Log($"Video360Player: Setting video URL to: {normalizedUrl} (original: {videoUrl})");
            
            player.url = normalizedUrl;

            // Use estimated duration if provided, otherwise will be obtained after preparation
            videoDuration = estimatedDuration > 0 ? estimatedDuration : 60; // Default 60s fallback

            // Configure RenderTexture
            RenderTexture targetRT = rt;
            
            // If no RT passed, try to use saved one or load from Resources
            if (targetRT == null)
            {
                // First try to use the saved RenderTexture from prefab
                if (savedRenderTexture != null)
                {
                    targetRT = savedRenderTexture;
                    Debug.Log($"Video360Player: Usando RenderTexture guardado del prefab: {targetRT.width}x{targetRT.height}");
                }
                else
                {
                    Debug.LogWarning("Video360Player: No RenderTexture pasado como parámetro. Intentando cargar desde Resources...");
                    targetRT = Resources.Load<RenderTexture>("360");
                    
                    if (targetRT == null)
                    {
                        Debug.LogError("Video360Player: No se encontró RenderTexture '360' en Resources. Debe pasar un RenderTexture como parámetro.");
                        Debug.LogError("Video360Player: Ejemplo: Video360Player.Instance.SetVideoURL(rt: miRenderTexture)");
                        return;
                    }
                    Debug.Log($"Video360Player: RenderTexture cargado desde Resources: {targetRT.width}x{targetRT.height}");
                }
            }

            // Ensure RenderTexture is created
            if (!targetRT.IsCreated())
            {
                Debug.LogWarning("Video360Player: RenderTexture not created, creating it now...");
                try
                {
                    targetRT.Create();
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Video360Player: Failed to create RenderTexture: {e.Message}");
                    return;
                }
            }

            // Assign to VideoPlayer
            player.targetTexture = targetRT;
            
            // Assign to skybox material
            try
            {
                skyboxMaterial.SetTexture("_MainTex", targetRT);
                Debug.Log($"Video360Player: RenderTexture configured - Size: {targetRT.width}x{targetRT.height}, Format: {targetRT.format}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Video360Player: Failed to set texture on skybox material: {e.Message}");
                return;
            }

            player.SetDirectAudioVolume(0, volume);

            this.endFadeWhenEnd = endFadeWhenEnd;
            onEndVideo = onEnd;
            onPlayVideo = onPlay;

            desiredOrientation = initialOrientation;

            if (skyboxMaterial != null)
            {
                RenderSettings.skybox = skyboxMaterial;
            }

            // Prepare the video
            if (!displayPanelFade)
            {
                player.prepareCompleted += OnVideoPrepared;
            }

            Debug.Log($"Video360Player: ===== INICIANDO CARGA DE VIDEO =====");
            Debug.Log($"Video360Player: Ruta original: {videoUrl}");
            Debug.Log($"Video360Player: Ruta normalizada: {normalizedUrl}");
            Debug.Log($"Video360Player: VideoPlayer source: {player.source}, targetTexture: {(player.targetTexture != null ? $"{player.targetTexture.width}x{player.targetTexture.height}" : "null")}");
            
            // Add error handling for video loading
            player.errorReceived -= OnVideoError; // Remove previous handler if exists
            player.errorReceived += OnVideoError; // Add new handler
            
            player.started -= OnVideoStarted; // Remove previous handler if exists
            player.started += OnVideoStarted; // Add new handler


            try
            {
                Debug.Log($"Video360Player: Llamando a Prepare() para buscar el video...");
                player.Prepare();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Video360Player: ===== EXCEPCIÓN AL PREPARAR VIDEO =====");
                Debug.LogError($"Video360Player: Error: {e.Message}");
                Debug.LogError($"Video360Player: StackTrace: {e.StackTrace}");
                return;
            }

            PlayVideo(displayPanelFade, panelFadeText);
        }

        private void OnVideoPrepared(VideoPlayer source)
        {
            if (player == null || source == null)
            {
                Debug.LogError("Video360Player: VideoPlayer or source is null in OnVideoPrepared!");
                return;
            }

            // Unregister the event handler to avoid multiple invocations
            player.prepareCompleted -= OnVideoPrepared;
            
            Debug.Log($"Video360Player: ===== VIDEO ENCONTRADO Y PREPARADO EXITOSAMENTE =====");
            Debug.Log($"Video360Player: URL del video: {player.url}");
            Debug.Log($"Video360Player: Resolución del video: {source.width}x{source.height}");
            Debug.Log($"Video360Player: FPS del video: {source.frameRate}");
            Debug.Log($"Video360Player: Tiene audio: {(source.audioTrackCount > 0 ? "Sí" : "No")}");
            
            // Get video duration if it's an external video (URL/path)
            if (isExternalVideo)
            {
                videoDuration = source.length;
                Debug.Log($"Video360Player: Duración del video: {videoDuration} segundos ({videoDuration / 60:F2} minutos)");
            }
            
            try
            {
                player.Play();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Video360Player: Error playing video: {e.Message}");
                return;
            }

            VRUtils.WaitForSeconds(() =>
            {
                if (videoSkipped)
                {
                    Debug.Log("Skipped Video");
                    return;
                }
                OnEndVideo();

            }, (float)videoDuration * endPercent);

            // Call EndFadeToVideo when the video is fully loaded
            if (Fade.Instance != null)
            {
                Fade.Instance.EndFade(() =>
                {
                    onPlayVideo?.Invoke();
                    // Set Camera to 360 Video
                    if (Camera.main != null)
                    {
                        Camera.main.clearFlags = CameraClearFlags.Skybox;
                    }
                });
            }
            else
            {
                onPlayVideo?.Invoke();
                if (Camera.main != null)
                {
                    Camera.main.clearFlags = CameraClearFlags.Skybox;
                }
            }
        }

        private void PlayVideo(bool displayPanelFade, string panelFadeText)
        {
            Action onMiddeFade = () =>
            {
                if (desiredOrientation)
                {
                    VRUtils.SetCameraToPosition(desiredOrientation, false, true);
                }

                if (displayPanelFade)
                {
                    StartCoroutine(DelayedEndFade());
                }
                else
                {
                    if (Camera.main != null)
                    {
                        Camera.main.cullingMask = videoMask;
                    }
                }
            };

            if (Fade.Instance != null)
            {
                Fade.Instance.StartFade(onMiddeFade);

                if (Fade.Instance.isfading)
                {
                    onMiddeFade.Invoke();
                    return;
                }
            }
            else
            {
                onMiddeFade.Invoke();
            }

        }

        public void SkipVideo()
        {
            videoSkipped = true;
            OnEndVideo();
        }

        public void OnEndVideo()
        {
            if (Fade.Instance != null)
            {
                Fade.Instance.StartFade(() =>
                {
                    CleanupVideo();

                    if (endFadeWhenEnd)
                    {
                        if (Camera.main != null)
                        {
                            Camera.main.cullingMask = defaultMask;
                            Camera.main.clearFlags = CameraClearFlags.Color;
                        }

                        onEndVideo?.Invoke();

                        Fade.Instance.EndFade();
                    }
                    else
                    {
                        onEndVideo?.Invoke();
                    }
                });
            }
            else
            {
                CleanupVideo();
                if (endFadeWhenEnd && Camera.main != null)
                {
                    Camera.main.cullingMask = defaultMask;
                    Camera.main.clearFlags = CameraClearFlags.Color;
                }
                onEndVideo?.Invoke();
            }
        }

        private void CleanupVideo()
        {
            if (player != null)
            {
                try
                {
                    player.Stop();

                    // Clear video source (either clip or URL)
                    if (isExternalVideo)
                    {
                        player.url = null;
                        isExternalVideo = false;
                    }
                    else
                    {
                        player.clip = null;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Video360Player: Error cleaning up video: {e.Message}");
                }
            }
        }

        IEnumerator DelayedEndFade()
        {
            yield return new WaitForSeconds(3f);

            if (Fade.Instance != null)
            {
                Fade.Instance.EndFade(() =>
                {
                    if (player != null)
                    {
                        player.Play();
                    }
                    VRUtils.WaitForSeconds(OnEndVideo, (float)videoDuration * endPercent);

                    onPlayVideo?.Invoke();

                    //Set Camera to 360 Video
                    if (Camera.main != null)
                    {
                        Camera.main.clearFlags = CameraClearFlags.Skybox;
                    }
                });
            }
            else
            {
                if (player != null)
                {
                    player.Play();
                }
                VRUtils.WaitForSeconds(OnEndVideo, (float)videoDuration * endPercent);
                onPlayVideo?.Invoke();
                if (Camera.main != null)
                {
                    Camera.main.clearFlags = CameraClearFlags.Skybox;
                }
            }
        }

        /// <summary>
        /// Callback cuando ocurre un error al cargar/reproducir el video
        /// </summary>
        private void OnVideoError(VideoPlayer source, string message)
        {
            if (videoErrorLogged) return; // Evitar múltiples logs del mismo error
            
            videoErrorLogged = true;
            Debug.LogError($"Video360Player: ===== ERROR AL CARGAR VIDEO =====");
            Debug.LogError($"Video360Player: Mensaje de error: {message}");
            Debug.LogError($"Video360Player: URL intentada: {(player != null ? player.url : "unknown")}");
                Debug.LogError($"Video360Player: El video NO se encontró o no se puede reproducir.");
                Debug.LogError($"Video360Player: Verifica que:");
                string persistentPath = Application.persistentDataPath;
                Debug.LogError($"Video360Player:   1. El archivo {videoFileName} exista en: {persistentPath}");
                Debug.LogError($"Video360Player:   2. Para copiar: adb push {videoFileName} {persistentPath}/{videoFileName}");
                Debug.LogError($"Video360Player:   3. El formato del video sea compatible (MP4)");
                Debug.LogError($"Video360Player:   4. El archivo no esté corrupto");
        }

        /// <summary>
        /// Callback cuando el video comienza a reproducirse (confirma que se encontró)
        /// </summary>
        private void OnVideoStarted(VideoPlayer source)
        {
            Debug.Log($"Video360Player: ===== VIDEO ENCONTRADO Y REPRODUCIENDO ===== ");
            Debug.Log($"Video360Player: Video iniciado correctamente desde: {source.url}");
            Debug.Log($"Video360Player: El video existe y se puede reproducir correctamente.");
        }

        /// <summary>
        /// Normaliza la ruta del video para Android. Agrega el prefijo 'file://' si es necesario.
        /// </summary>
        private string NormalizeVideoPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return path;

            // Si ya tiene protocolo (http, https, file), devolver como está
            if (path.StartsWith("http://") || path.StartsWith("https://") || path.StartsWith("file://"))
                return path;

            // Si es una ruta absoluta (empieza con /), agregar file://
            // Funciona tanto para /sdcard/DCIM/ como para Application.persistentDataPath
            if (path.StartsWith("/"))
            {
                // En Android, usar file:// para rutas absolutas
                return "file://" + path;
            }

            return path;
        }

    }
}