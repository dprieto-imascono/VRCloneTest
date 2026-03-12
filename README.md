# VR Template - Imascono VR SDK (PICO)

Template completo para desarrollo de aplicaciones VR compatibles con **PICO**. Incluye sistemas de gestión de escenas, audio, video 360º, tracking de manos e interacciones.

## 📋 Índice

- [Configuración Inicial](#configuración-inicial)
- [Escenas del Proyecto](#-escenas-del-proyecto)
- [Videos 360º en PICO](#-videos-360º-en-pico)
- [Hand Tracking en PICO](#-hand-tracking-en-pico)
- [Funcionalidades](#️-funcionalidades)
  - [Incluido](#-incluido)
- [Scripts Principales](#-scripts-principales)
  - [Managers](#managers)
  - [Tracking de Manos](#tracking-de-manos)
  - [Interacciones](#interacciones)
  - [Helpers](#helpers)
- [Limitaciones](#️-limitaciones)

---

### Configuración Inicial
1. Abre el proyecto en Unity
2. Ve a `File` → `Build Settings` → Selecciona `Android`
3. Configura XR: `Edit` → `Project Settings` → `XR Plug-in Management` → Habilita `PXR` (PICO)
4. Activa Hand Tracking: `Edit` → `Project Settings` → `XR Plug-in Management` → `PICO` → Marca `Hand Tracking`
5. Usa la escena `video360Pico` como base o crea una nueva

---

## 🎬 Escenas del Proyecto

El proyecto incluye las siguientes escenas preconfiguradas:

### `video360Pico.unity`
**Ubicación**: `Assets/Imascono VR/Scenes/video360Pico.unity`

**Propósito**: Escena completamente configurada y lista para usar con videos 360º en PICO.

**Contiene**:
- ✅ `CommonManagers` (incluye Video360, FadeManager, SceneController, AudioManager, Store)
- ✅ `XRHands [Pico Integration]` (sistema VR completo con tracking de manos)
- ✅ `Video360Player` configurado y listo
- ✅ `Directional Light`
- ✅ Lighting Settings configurado con material de skybox

**Uso**: 
- Abre esta escena directamente para empezar a trabajar con videos 360º
- Solo necesitas agregar tu video en `Resources/en-US/Scene1/Videos/360/` y configurarlo mediante `Video360Player`
- Ideal para proyectos que requieren reproducción de videos 360º con tracking de manos

---

### `Debug.unity`
**Ubicación**: `Assets/Imascono VR/Scenes/Debug.unity`

**Propósito**: Escena de prueba y desarrollo para testing de funcionalidades del template.

**Contiene**:
- ✅ `CommonManagers` con todos los sistemas básicos
- ✅ `XRHands [Meta Integration]` o `XRHands [Pico Integration]` (según configuración)
- ✅ Elementos de prueba para interacciones

**Uso**:
- Úsala para probar funcionalidades antes de implementarlas en tu proyecto
- Ideal para desarrollo y debugging
- Puedes agregar objetos de prueba para testear interacciones, audio, etc.

---

### `0 - Bootstrap.unity`
**Ubicación**: `Assets/0 - Bootstrap.unity`

**Propósito**: Escena de inicialización del proyecto (si se usa sistema de carga de escenas).

**Uso**:
- Escena mínima que puede usarse como punto de entrada
- Normalmente carga otras escenas mediante `SceneController`
- Opcional según tu arquitectura de proyecto

---

## 🎥 Videos 360º en PICO

### Paso 1: Preparar el Video
- Coloca tu video en: `Assets/Resources/en-US/Scene1/Videos/360/`
- Formato: MP4 equirectangular (4K recomendado)
- Configura el video en Unity: `Import Type` = `Video Clip`
- **Nota**: La carpeta incluye un `README.txt` con instrucciones. Los archivos `.mp4` están excluidos del repositorio (ver `.gitignore`).

### Paso 2: Crear Material Skybox
1. Crea un nuevo Material en `Assets/Imascono VR/Videos/`
2. Nómbralo `Skybox360`
3. Cambia el **Shader** de `Standard` a `Skybox/Panoramic`
4. Asigna el RenderTexture `360` a la propiedad `_MainTex`
5. Asigna este material al campo `skyboxMaterial` del componente `Video360Player` en el prefab `Video360`

### Paso 3: Usar Escena Preconfigurada
**Escena lista**: `video360Pico` contiene toda la configuración necesaria.

**Si creas tu propia escena**, debe incluir:
- ✅ `Directional Light`
- ✅ `CommonManagers` (prefab)
- ✅ `XRHands [Pico Integration]` (prefab)

### Paso 4: Configurar Lighting ⚠️ OBLIGATORIO
1. `Window` → `Rendering` → `Lighting`
2. En **Environment** → **Skybox Material**: arrastra `Skybox360.mat`
3. **Sin este paso el video NO se verá**

### Paso 5: Reproducir Video

#### Opción A: Video desde Assets (tradicional)
- Usa `Video360Player.Instance.SetVideoClip(videoClip)` para reproducir videos
- El video debe estar en `Resources/en-US/Scene1/Videos/360/` o asignado como VideoClip
- Ejemplo:
```csharp
VideoClip miVideo = Resources.Load<VideoClip>("en-US/Scene1/Videos/360/nombre_video");
Video360Player.Instance.SetVideoClip(miVideo, volume: 1f, onEnd: () => Debug.Log("Video terminado"));
```

#### Opción B: Video Externo (recomendado para reducir tamaño de APK) ⭐
**Nueva funcionalidad**: Carga videos desde URL o almacenamiento externo para reducir el tamaño de la APK.

**Ventajas:**
- ✅ Reduce significativamente el tamaño de la APK
- ✅ Permite actualizar videos sin recompilar la app
- ✅ Soporta streaming desde servidor
- ✅ Soporta carga desde almacenamiento externo del dispositivo

**Ruta predeterminada configurada:**
- Por defecto, el video se carga desde `Application.persistentDataPath` (no requiere permisos especiales)
- El nombre del archivo por defecto es `videoTest.mp4`
- Puedes cambiar el nombre del archivo en el Inspector de Unity en el componente `Video360Player` (campo `Video File Name`)
- **Ventaja**: `Application.persistentDataPath` es un directorio privado de la app que no requiere permisos `READ_EXTERNAL_STORAGE`

**Ejemplos de uso:**

1. **Uso más simple - Ruta predeterminada (Application.persistentDataPath):**
```csharp
// Carga automáticamente desde Application.persistentDataPath/videoObra.mp4 sin especificar nada
// La ruta se genera dinámicamente: Application.persistentDataPath/videoObra.mp4
// Ejemplo: /sdcard/Android/data/com.imascono.VRTemplate2/files/videoObra.mp4
Video360Player.Instance.SetVideoURL();
```

   **Para copiar el video a la ruta correcta:**
```bash
# Copiar video a Application.persistentDataPath
# La ruta se genera dinámicamente según el nombre del paquete de la app
# Ejemplo para com.imascono.VRTemplate2:
adb push videoObra.mp4 /sdcard/Android/data/com.imascono.VRTemplate2/files/videoObra.mp4
# O usa: adb push videoObra.mp4 $(adb shell "run-as com.imascono.VRTemplate2 pwd")/files/videoObra.mp4
```

2. **Desde URL (streaming):**
```csharp
string videoUrl = "https://tu-servidor.com/videos/360/video.mp4";
Video360Player.Instance.SetVideoURL(
    videoUrl, 
    volume: 1f, 
    onEnd: () => Debug.Log("Video terminado")
);
```

2. **Desde Application.persistentDataPath (Recomendado - Sin permisos):**
```csharp
// Usa Application.persistentDataPath (no requiere permisos especiales)
string videoPath = Path.Combine(Application.persistentDataPath, "videoTest.mp4");
Video360Player.Instance.SetVideoURL(
    videoPath,
    volume: 1f,
    estimatedDuration: 120 // Duración estimada en segundos (opcional)
);
```

   **Otras rutas (requieren permisos):**
```csharp
// Desde carpeta DCIM (requiere READ_EXTERNAL_STORAGE)
string videoPath = "/sdcard/DCIM/videoTest.mp4";

// Desde Downloads (requiere READ_EXTERNAL_STORAGE)
string videoPath = "/sdcard/Download/video360.mp4";

Video360Player.Instance.SetVideoURL(videoPath, volume: 1f);
```

3. **Desde URL con todas las opciones:**
```csharp
Video360Player.Instance.SetVideoURL(
    videoUrl: "https://tu-servidor.com/videos/360/video.mp4",
    initialOrientation: transformOrientacion,
    displayPanelFade: true,
    panelFadeText: "Cargando video...",
    onEnd: () => { Debug.Log("Video finalizado"); },
    endFadeWhenEnd: true,
    onPlay: () => { Debug.Log("Video iniciado"); },
    volume: 0.8f,
    endPercent: 1.0f, // Reproducir 100% del video
    estimatedDuration: 120.0 // Opcional: ayuda a calcular el fin del video antes de cargarlo
);
```

**Notas importantes:**
- ✅ **Application.persistentDataPath (Recomendado)**: No requiere permisos especiales. Es el directorio privado de tu app
- 🔒 **Permisos Android**: Si cargas desde `/sdcard/DCIM/` u otras rutas externas, necesitas permisos `READ_EXTERNAL_STORAGE` en tu `AndroidManifest.xml`
- 🌐 **Internet**: Para URLs remotas, verifica que la app tenga permiso `INTERNET`
- 📱 **Formato**: El video debe ser MP4 equirectangular (igual que los videos internos)
- ⏱️ **Duración**: Si no proporcionas `estimatedDuration`, el sistema la obtendrá automáticamente cuando el video se prepare
- 📂 **Copiar video**: Para copiar el video a `Application.persistentDataPath`, usa:
  ```bash
  # La ruta se adapta automáticamente al nombre del paquete de tu app
  # Reemplaza "com.imascono.VRTemplate2" con tu Package Name si es diferente
  adb push videoObra.mp4 /sdcard/Android/data/com.imascono.VRTemplate2/files/videoObra.mp4
  ```
  
  **Nota**: El nombre del paquete (`com.imascono.VRTemplate2`) se obtiene automáticamente de `Application.persistentDataPath` en tiempo de ejecución, por lo que el código se adapta dinámicamente si cambias el Package Name en Unity.

---

## 🤲 Hand Tracking en PICO

### Configuración del Proyecto

1. **Activar Hand Tracking en PICO Settings**:
   - `Edit` → `Project Settings` → `XR Plug-in Management` → `PICO`
   - O edita `Assets/Package/Resources/PXR_ProjectSetting.asset`
   - Marca `Hand Tracking` (debe estar en `true`)

2. **Opciones Adicionales** (opcionales):
   - `Adaptive Hand Model`: El modelo de mano se adapta al tamaño real de la palma del usuario
   - `High Frequency Tracking (60Hz)`: Tracking a mayor frecuencia para mayor suavidad (mayor consumo de batería)

### Configuración en la Escena

1. **Agregar Prefab de Manos**:
   - Arrastra `Assets/Imascono VR/Imascono VR SDK/Prefab/XRHands [Pico Integration].prefab` a tu escena
   - Este prefab incluye:
     - `HandsManager` (componente que gestiona las manos)
     - Dos `HandController` (izquierda y derecha)
     - Integración con el SDK de PICO para tracking

2. **Verificar Visibilidad durante Video 360º**:
   - Las manos deben estar en un layer visible durante la reproducción del video
   - Opción A: Modificar `Video Mask` del prefab `Video360` para incluir el layer `Default` (donde están las manos)
   - Opción B: Cambiar las manos al layer `AlwaysVisible` (layer 10)

### Configuración en el Dispositivo PICO

- Asegúrate de que el hand tracking esté habilitado en la configuración del dispositivo PICO
- Ve a `Settings` → `Hand Tracking` en el dispositivo
- Algunos modelos requieren activarlo manualmente

### Uso del Hand Tracking

- **Pinch**: Acerca el pulgar al índice o medio para activar el rayo
- **Grab**: Cierra la mano (dedos cerca de la palma) para agarrar objetos
- **Rayos**: Los rayos se activan automáticamente cuando haces pinch
- **Interacción con botones**: Usa el pinch para hacer click en botones interactivos

---

## ⚙️ Funcionalidades

### ✅ Incluido
- **Videos 360º**: Reproducción como skybox con fade automático
- **Tracking de Manos**: Gestos, pinching, grabbing, rayos
- **Gestión de Escenas**: Carga asíncrona con transiciones
- **Audio**: Voice Over y SFX con sincronización de eventos
- **UI VR**: Paneles en manos, botones interactivos
- **Store**: Sistema multiidioma para recursos (audio/texto)
- **Analytics**: Tracking básico de eventos

---

## 📚 Scripts Principales

### Managers

#### Video360Player
**Uso**: `Video360Player.Instance.SetVideoClip(videoClip, volume: 1f, onEnd: callback)`
- Reproduce videos 360º como skybox
- Cambia automáticamente `Camera.main.clearFlags` a `Skybox`
- Controla el `cullingMask` de la cámara durante la reproducción

#### SceneController
**Uso**: `SceneController.Instance.LoadScene(sceneIndex, autoFadeToEnter)`
- Carga escenas con fade
- `NextScene()` para siguiente escena en Build Settings

#### AudioManager
**Uso**: 
- `AudioManager.Instance.PlayAudioSFX(clip)` - Efectos de sonido
- `AudioManager.Instance.SetAndPlayAudio(audioId, callback)` - Voice Over por ID
- `AudioManager.Instance.IsPlaying` - Estado de reproducción

#### Fade
**Uso**: 
- `Fade.Instance.StartFade(callback)` - Fade a negro
- `Fade.Instance.EndFade(callback)` - Fade a transparente
- `Fade.Instance.FadeTo(alpha, duration, callback)` - Fade personalizado

#### Store
**Uso**:
- `Store.Instance.GetAudio(id)` - Obtiene audio por ID
- `Store.Instance.GetText(id)` - Obtiene texto por ID
- `Store.Instance.ChangeLanguage(langcode)` - Cambia idioma

### Tracking de Manos

#### HandsManager
- `HandsManager.instance.leftHand` / `rightHand` - Referencias a las manos

#### HandController
- `hand.isGrabing` - Estado de grabbing
- `hand.isPitching` - Estado de pinch
- `hand.isStartingToPinch` - Estado de inicio de pinch
- `hand.ChangeColorOfHand(color)` - Cambia color
- `hand.ControlVisibility(bool)` - Muestra/oculta mano
- `hand.canDisplayRay` - Controla si se muestra el rayo

### Interacciones

#### Grabbable
**Componente**: Agrega a objetos agarrables
- Requiere: `Rigidbody` + `BoxCollider` (trigger)
- Eventos: `OnGrab`, `OnUpdate`, `OnRelease`
- Propiedades: `hasGravity`, `isSticky`, `freeGrab`

#### ButtonInteraction
**Componente**: Agrega a botones interactivos
- Requiere: `Collider` (trigger) + `Rigidbody`
- Eventos: `OnClick`, `OnHover`, `OnExit`
- Se activa con rayos desde las manos (pinch)

### Helpers

- **FollowCamera**: Objeto sigue la cámara
- **LookAt**: Objeto mira hacia objetivo/cámara
- **PositionPanel**: Posiciona UI relativo a cámara
- **ChestPosition**: Posiciona a altura del pecho
- **MantainOrientation**: Mantiene orientación independiente
