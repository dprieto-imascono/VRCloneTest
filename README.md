# VR Template - Imascono VR SDK

Template completo para desarrollo de aplicaciones VR compatibles con **Meta Quest** y **PICO**. Incluye sistemas de gestión de escenas, audio, video 360º, tracking de manos e interacciones.

## 📋 Índice

- [Configuración Inicial](#configuración-inicial)
- [Escenas del Proyecto](#-escenas-del-proyecto)
- [Videos 360º en Meta Quest](#-videos-360º-en-meta-quest)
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
3. Configura XR: `Edit` → `Project Settings` → `XR Plug-in Management` → Habilita `Oculus` o `PXR`
4. Usa la escena `video360Meta` como base o crea una nueva

---

## 🎬 Escenas del Proyecto

El proyecto incluye las siguientes escenas preconfiguradas:

### `video360Meta.unity`
**Ubicación**: `Assets/Imascono VR/Scenes/video360Meta.unity`

**Propósito**: Escena completamente configurada y lista para usar con videos 360º en Meta Quest.

**Contiene**:
- ✅ `CommonManagers` (incluye Video360, FadeManager, SceneController, AudioManager, Store)
- ✅ `XRHands [Meta Integration]` (sistema VR completo con tracking de manos)
- ✅ `Directional Light`
- ✅ Lighting Settings configurado con `Skybox360.mat`

**Uso**: 
- Abre esta escena directamente para empezar a trabajar con videos 360º
- Solo necesitas agregar tu video en `Resources/en-US/Scene1/Videos/360/` y configurarlo mediante `Video360Player`
- Ideal para proyectos que requieren reproducción de videos 360º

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

## 🎥 Videos 360º en Meta Quest

### Paso 1: Preparar el Video
- Coloca tu video en: `Assets/Resources/en-US/Scene1/Videos/360/`
- Formato: MP4 equirectangular (4K recomendado)
- Configura el video en Unity: `Import Type` = `Video Clip`
- **Nota**: La carpeta incluye un `README.txt` con instrucciones. Los archivos `.mp4` están excluidos del repositorio (ver `.gitignore`).

### Paso 2: Configurar Material Skybox
1. Abre `Assets/Imascono VR/Videos/Skybox360.mat`
2. Cambia el **Shader** de `Standard` a `Skybox/Panoramic`
3. Verifica que el RenderTexture `360` esté asignado

### Paso 3: Usar Escena Preconfigurada
**Escena lista**: `video360Meta` contiene toda la configuración necesaria.

**Si creas tu propia escena**, debe incluir:
- ✅ `Directional Light`
- ✅ `CommonManagers` (prefab)
- ✅ `XRHands [Meta Integration]` (prefab)

### Paso 4: Configurar Lighting ⚠️ OBLIGATORIO
1. `Window` → `Rendering` → `Lighting`
2. En **Environment** → **Skybox Material**: arrastra `Skybox360.mat`
3. **Sin este paso el video NO se verá**

### Paso 5: Reproducir Video
- Usa `Video360Player.Instance.SetVideoClip(videoClip)` para reproducir videos
- El video debe estar en `Resources/en-US/Scene1/Videos/360/` o asignado como VideoClip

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
- `hand.ChangeColorOfHand(color)` - Cambia color
- `hand.ControlVisibility(bool)` - Muestra/oculta mano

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
- Se activa con rayos desde las manos

### Helpers

- **FollowCamera**: Objeto sigue la cámara
- **LookAt**: Objeto mira hacia objetivo/cámara
- **PositionPanel**: Posiciona UI relativo a cámara
- **ChestPosition**: Posiciona a altura del pecho
- **MantainOrientation**: Mantiene orientación independiente

---

