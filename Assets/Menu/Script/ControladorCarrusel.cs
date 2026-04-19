using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Necesario para acceder a elementos de UI (Graphic, Image, RawImage)

// Esta clase nos permite agrupar imágenes desde el Inspector
[System.Serializable]
public class GrupoDeImagenes
{
    public string nombreDelGrupo = "Grupo"; // Para que no te pierdas en el Inspector
    public List<Graphic> imagenes; // Usamos Graphic para que acepte tanto Image como RawImage
}

public class ControladorCarrusel : MonoBehaviour
{
    [Header("Configuración de los Grupos")]
    public List<GrupoDeImagenes> grupos;

    [Header("Tiempos (en segundos)")]
    public float tiempoDeAparicion = 1.5f; // Tiempo que tarda en hacer el Fade In / Fade Out
    public float tiempoVisible = 3.0f;     // Tiempo que se quedan quietas para que el jugador las vea

    void OnEnable()
    {
        // 1. Apagamos TODAS las imágenes al encender el menú para empezar limpios
        foreach (var grupo in grupos)
        {
            foreach (var img in grupo.imagenes)
            {
                CambiarAlpha(img, 0f);
            }
        }

        // 2. Iniciamos el bucle infinito
        StartCoroutine(RutinaCarrusel());
    }

    void OnDisable()
    {
        // 3. Cuando se apaga el menú, detenemos la corrutina forzosamente 
        // para que no haya errores de memoria ni se quede a medias.
        StopAllCoroutines();
    }

    IEnumerator RutinaCarrusel()
    {
        int indiceActual = 0;

        // Bucle infinito para que se repita por siempre
        while (true)
        {
            // Paso A: Hacer que el grupo actual aparezca (Fade In)
            yield return StartCoroutine(HacerFade(grupos[indiceActual], 0f, 1f));

            // Paso B: Dejar que el usuario las admire
            yield return new WaitForSeconds(tiempoVisible);

            // Paso C: Desaparecerlas suavemente (Fade Out)
            yield return StartCoroutine(HacerFade(grupos[indiceActual], 1f, 0f));

            // Paso D: Pasar al siguiente grupo. Si llegamos al final, volvemos al 0.
            indiceActual++;
            if (indiceActual >= grupos.Count)
            {
                indiceActual = 0;
            }
        }
    }

    IEnumerator HacerFade(GrupoDeImagenes grupo, float alphaInicio, float alphaFin)
    {
        float tiempoPasado = 0f;

        while (tiempoPasado < tiempoDeAparicion)
        {
            tiempoPasado += Time.deltaTime;
            // Calculamos el alpha actual basado en el tiempo
            float nuevoAlpha = Mathf.Lerp(alphaInicio, alphaFin, tiempoPasado / tiempoDeAparicion);

            // Se lo aplicamos a todas las imágenes de este grupo
            foreach (var img in grupo.imagenes)
            {
                CambiarAlpha(img, nuevoAlpha);
            }

            yield return null; // Esperamos al siguiente frame
        }

        // Nos aseguramos de que termine exactamente en el valor final (1 o 0)
        foreach (var img in grupo.imagenes)
        {
            CambiarAlpha(img, alphaFin);
        }
    }

    // Función de ayuda para cambiar el canal Alpha (transparencia) sin afectar el color
    void CambiarAlpha(Graphic img, float alpha)
    {
        if (img != null)
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }
}