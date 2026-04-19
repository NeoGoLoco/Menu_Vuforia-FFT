using UnityEngine;

// Animador procedural para la Interfaz de Usuario (UI).
// En lugar de usar el componente 'Animator' de Unity (que es pesado y drena la batería en móviles), utilizo funciones trigonométricas puras (Mathf.Sin) para crear animaciones de reposo (idle).
// Esto mantiene el menú dinámico y "vivo" con un costo de rendimiento en CPU prácticamente nulo.

public class AnimadorMenuUI : MonoBehaviour
{
    [Header("Efecto de Flote (Botones)")]
    // Usamos RectTransform porque estamos manipulando UI. Array para animar múltiples botones a la vez.
    public RectTransform[] botonesFlotantes;
    public float velocidadFlote = 2f;
    public float alturaFlote = 10f;

    [Header("Efecto de Latido (Título)")]
    public RectTransform titulo;
    public float velocidadLatido = 3f;
    public float variacionEscala = 0.05f;

    // Almacenamos los estados originales. Si no hacemos esto y la pantalla cambia de tamaño,
    // los botones saldrían volando fuera del Canvas.
    private Vector3[] posicionesIniciales;
    private Vector3 escalaInicialTitulo;

    void Start()
    {
        // Inicializamos el array con el tamaño exacto de los botones que asignamos en el Inspector.
        posicionesIniciales = new Vector3[botonesFlotantes.Length];

        for (int i = 0; i < botonesFlotantes.Length; i++)
        {
            if (botonesFlotantes[i] != null)
                // Usamos anchoredPosition (y no localPosition) para respetar los anclajes (Anchors) del Canvas.
                posicionesIniciales[i] = botonesFlotantes[i].anchoredPosition;
        }

        if (titulo != null)
            escalaInicialTitulo = titulo.localScale;
    }

    void Update()
    {
        // Cacheamos Time.time en una variable. Leerlo una sola vez por frame es una micro-optimización.
        float ondaTiempo = Time.time;

        // 1. Lógica de Flotación (Arriba / Abajo)
        for (int i = 0; i < botonesFlotantes.Length; i++)
        {
            if (botonesFlotantes[i] != null)
            {
                // La onda Seno oscila entre -1 y 1. Al multiplicarla por la altura, creamos el vaivén.
                float nuevoY = posicionesIniciales[i].y + (Mathf.Sin(ondaTiempo * velocidadFlote) * alturaFlote);

                botonesFlotantes[i].anchoredPosition = new Vector2(posicionesIniciales[i].x, nuevoY);
            }
        }

        // 2. Lógica de Latido (Escala)
        if (titulo != null)
        {
            // El +1 inicial garantiza que la escala base sea del 100% (1.0). 
            // El Seno sumará y restará la variación (ej. oscilará entre 0.95 y 1.05).
            float multiplicadorEscala = 1f + (Mathf.Sin(ondaTiempo * velocidadLatido) * variacionEscala);

            titulo.localScale = escalaInicialTitulo * multiplicadorEscala;
        }
    }
}