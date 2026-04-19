using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controlador principal del menú de inicio de la aplicación.
// Me enfoqué en la retroalimentación visual y sonora de la interfaz.
// En lugar de cambiar de escena instantáneamente, utilizo corrutinas para asegurar 
// que los efectos de sonido terminen de reproducirse antes de que el motor congele el hilo principal para cargar la escena de Realidad Aumentada.
public class MenuPrincipal : MonoBehaviour
{
    [Header("Efectos de Sonido")]
    // Centralizamos el AudioSource para no tener múltiples componentes de audio en la jerarquía.
    public AudioSource reproductorSonidos;
    public AudioClip sonidoClic;
    public AudioClip sonidoHover;

    // Métodos Start y Update vacíos eliminados para mantener el código limpio 
    // y no gastar ciclos de CPU innecesarios (Unity los llama aunque estén vacíos).

    /// <summary>
    /// Disparado por el evento EventTrigger (PointerEnter) en los botones de la UI.
    /// Da retroalimentación inmediata cuando el usuario pasa el dedo/mouse sobre una opción.
    /// </summary>
    public void ReproducirSonidoHover()
    {
        // Siempre valido que las referencias existan para evitar molestos NullReferenceExceptions.
        if (reproductorSonidos != null && sonidoHover != null)
        {
            // PlayOneShot es ideal para UI porque permite que los sonidos se superpongan 
            // si el usuario pasa el dedo muy rápido por varios botones.
            reproductorSonidos.PlayOneShot(sonidoHover);
        }
    }
 
    // Disparado por el evento OnClick() tradicional.

    public void ReproducirSonidoBoton()
    {
        if (reproductorSonidos != null && sonidoClic != null)
        {
            reproductorSonidos.PlayOneShot(sonidoClic);
        }
    }

    // --- Lógica de Navegación ---

    public void EmpezarJuego()
    {
        // Iniciamos la corrutina en lugar de cargar directamente.
        StartCoroutine(CargarJuegoConRetraso());
    }

    IEnumerator CargarJuegoConRetraso()
    {
        ReproducirSonidoBoton();

        // Esperamos medio segundo. Esto le da tiempo al sonido de hacer "Pop" y 
        // a cualquier animación de botón (Fade, Escala) de terminar suavemente.
        yield return new WaitForSeconds(0.5f);

        // Cargamos la siguiente escena en el Build Index. Esto hace que el script sea modular
        // y reutilizable sin importar cómo se llame la escena de AR.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void CerrarJuego()
    {
        StartCoroutine(CerrarJuegoConRetraso());
    }

    IEnumerator CerrarJuegoConRetraso()
    {
        ReproducirSonidoBoton();

        // Mismo principio: permitimos que el usuario confirme auditivamente que presionó "Salir"
        // antes de matar el proceso de la aplicación.
        yield return new WaitForSeconds(0.5f);

        Application.Quit();

        // El Debug.Log es vital porque Application.Quit() no hace nada visualmente dentro del Editor de Unity,
        // así me aseguro de que el flujo de salida funciona durante las pruebas.
        Debug.Log("Saliendo de la aplicación...");
    }
}