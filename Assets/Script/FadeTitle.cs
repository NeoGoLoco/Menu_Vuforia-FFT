using UnityEngine;
using System.Collections;

// Script encargado de controlar la interfaz de usuario (UI) flotante de los modelos en Realidad Aumentada.
// Decidí usar CanvasGroup para manejar la transparencia de todo el bloque de UI de golpe, en lugar de pelearme con el canal Alpha de cada texto o imagen individual.

[RequireComponent(typeof(CanvasGroup))]
public class FadeTitle : MonoBehaviour
{
    [Header("Tiempos de Animación")]
    [Tooltip("Cuánto tarda el texto en aparecer o desaparecer por completo")]
    public float fadeDuration = 0.5f;
    [Tooltip("Tiempo que el nombre del modelo se queda visible antes de ocultarse solo")]
    public float displayDuration = 3.0f;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        // Cacheamos el componente para no gastar recursos buscándolo en cada frame.
        canvasGroup = GetComponent<CanvasGroup>();

        // Dato curioso: la UI empieza invisible para que no estorbe si la cámara aún no detecta nada.
        canvasGroup.alpha = 0f;
    }

    // Este es el gatillo que conectamos a los eventos "On Target Found" de Vuforia.
    public void PlayFadeSequence()
    {
        // En AR, la cámara a veces pierde y recupera el marcador en fracciones de segundo.
        // StopAllCoroutines evita que se encimen múltiples animaciones de Fade In/Out y la UI parpadee como loca.
        StopAllCoroutines();
        StartCoroutine(FadeRoutine());
    }

    // Gatillo para el evento "On Target Lost" de Vuforia.
    public void HideImmediate()
    {
        // Si el usuario quita la cámara bruscamente, cortamos cualquier animación a medias y ocultamos el texto de golpe.
        StopAllCoroutines();
        if (canvasGroup != null) canvasGroup.alpha = 0f;
    }

    // La corrutina principal que maneja el ciclo de vida del texto.
    IEnumerator FadeRoutine()
    {
        // Fase 1: Entrada suave (Fade In)
        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            // Lerp nos ayuda a hacer una transición matemática perfecta entre 0 (invisible) y 1 (visible)
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / fadeDuration);
            yield return null; // Esperamos al siguiente frame para seguir animando
        }
        canvasGroup.alpha = 1f; // Aseguramos que termine al 100% de opacidad para evitar errores de decimales.

        // Fase 2: Tiempo de lectura
        // Le damos al usuario unos segundos para leer qué modelo está viendo.
        yield return new WaitForSeconds(displayDuration);

        // Fase 3: Salida elegante (Fade Out)
        // Reciclamos la variable de tiempo para no crear basura en la memoria.
        time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            // Ahora vamos de 1 a 0
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, time / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f; // Limpiamos la pantalla.
    }
}