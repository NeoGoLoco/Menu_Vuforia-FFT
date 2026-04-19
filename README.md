Una experiencia interactiva de Realidad Aumentada desarrollada en **Unity** y **Vuforia Engine**. Este proyecto no solo proyecta modelos 3D sobre marcadores físicos, sino que se enfoca en el **UX (Diseño de Experiencia)** mediante interfaces reactivas, animaciones de entrada dinámicas y una conexión inmersiva a través de audio-reactividad.

## Características Principales:

* Reconocimiento instantáneo de `Image Targets` para anclar modelos 3D en el mundo real.
* Los modelos no son estáticos. Utilizando análisis de espectro (FFT), los elementos 3D reaccionan físicamente a las  frecuencias bajas de la música de fondo (bass-boosted rotation).
* En lugar de un *spawn* instantáneo y aburrido, los modelos emergen con físicas de rebote y partículas, dándoles peso y presencia.
* Etiquetas y nombres de modelos que aparecen mediante un elegante *Fade In/Out*, gestionado por corrutinas blindadas contra las pérdidas bruscas de tracking (anti-flickering).

## Tecnologías y Herramientas:

* **Motor:** Unity 3D (Versión: 6000.3.9f1)
* **AR SDK:** Vuforia Engine
* **Lenguaje:** C#
* **UI:** TextMeshPro & Canvas Group
* **Compilación:** Android (OpenGLES3 / ARM64)

## Arquitectura de Código (Algunos ejemplos):

* `AparicionEpica.cs`: Lee el espectro de audio mediante `GetSpectrumData` para influir matemáticamente en la rotación del `Transform` local del modelo.
* `FadeTitle.cs`: Administra el ciclo de vida del Canvas de la interfaz usando `StopAllCoroutines()` dentro de los `Observer Event Handlers` de Vuforia, previniendo cuellos de botella y glitches visuales cuando el rastreo de la cámara es inestable.

## Instalación recomendada:

1. Clona este repositorio.
2. Ábrelo con Unity Hub asegurándote de tener instalado el módulo de **Android Build Support**.
3. Importa tu propia licencia de desarrollador de Vuforia en `Window > Vuforia Configuration`.
4. Integra los marcadores (Image Targets) en tu marcador de preferencia o puedes utilizar las imágenes de la carpeta
Menu/Imagenes, dale Play y pruebalos en la cámara. Puedes abrirlos en tu monitor o imprimirlos.
5. Presiona Play en el Editor o compila el `.apk` para Android.
