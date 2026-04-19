using UnityEngine;

// Script diseñado para controlar una bandera compuesta por dos mallas separadas (cara frontal y trasera).
// Decidí abordarlo mediante animación procedural (Mathf.Sin) en lugar de físicas de tela (Cloth), ya que las físicas de tela son muy costosas para el procesador en dispositivos móviles con Realidad Aumentada.
public class ControladorDosBanderas : MonoBehaviour
{
    [Header("Tus dos objetos de la bandera")]
    // Necesitamos dos caras porque los planos estándar de Unity (y muchos shaders de AR) hacen "culling" y vuelven invisible la parte trasera. Aquí amarramos ambas caras.
    public Transform caraFrontal;
    public Transform caraTrasera;

    [Header("Referencias del Asta")]
    public Transform puntoInicio;
    public Transform puntoMasAlto;

    [Header("Configuración de Izado")]
    public float velocidadSubida = 1f;
    public bool subirAlInicio = true;

    [Header("Efecto Ondeo (Arriba/Abajo)")]
    public bool simularViento = true;
    public float velocidadAleteo = 3f;
    [Tooltip("Qué tanto aletea en grados")]
    public float fuerzaAleteo = 4f;
    [Tooltip("Qué tanto flota arriba/abajo físicamente")]
    public float fuerzaSubirBajar = 0.05f;

    private bool estaSubiendo = false;
    private float tiempoOndeo = 0f;

    // Guardamos las rotaciones originales. Como una cara está girada 180 grados para ver hacia atrás, si aplicamos rotaciones absolutas arruinaríamos ese ajuste. Con esto respetamos su orientación base.
    private Quaternion rotInicialFrontal;
    private Quaternion rotInicialTrasera;

    // La coordenada maestra. En lugar de mover cada cara por separado y arriesgarme a que se desfasen,
    // muevo este ancla virtual y obligo a ambas caras a copiarla.
    private Vector3 posicionLocalAncla;

    void Start()
    {
        // Cacheo las rotaciones originales al inicio de la escena.
        if (caraFrontal != null) rotInicialFrontal = caraFrontal.localRotation;
        if (caraTrasera != null) rotInicialTrasera = caraTrasera.localRotation;

        if (puntoInicio != null)
        {
            // Vital usar localPosition en Realidad Aumentada. Si usara position (global), 
            // la bandera volaría hacia el centro del universo de Unity en lugar de quedarse en el marcador.
            posicionLocalAncla = puntoInicio.localPosition;
            ActualizarAmbasCaras(posicionLocalAncla);
        }

        if (subirAlInicio) estaSubiendo = true;
    }

    void Update()
    {
        // 1. Lógica de Izado (Subida Unificada)
        if (estaSubiendo && puntoMasAlto != null)
        {
            // MoveTowards es perfecto para un movimiento lineal y constante, sin acelerones.
            posicionLocalAncla = Vector3.MoveTowards(posicionLocalAncla, puntoMasAlto.localPosition, velocidadSubida * Time.deltaTime);

            // Verifico si ya llegamos a la punta del asta usando un margen de error pequeño (0.01f)
            if (Vector3.Distance(posicionLocalAncla, puntoMasAlto.localPosition) < 0.01f)
            {
                estaSubiendo = false;
                posicionLocalAncla = puntoMasAlto.localPosition; // Aseguro que quede matemáticamente exacto
            }
        }

        // 2. Aplicar Viento y Flote (Animación Procedural)
        Vector3 posicionConFlote = posicionLocalAncla;

        if (simularViento)
        {
            // El tiempo fluye y alimenta a las funciones trigonométricas.
            tiempoOndeo += Time.deltaTime * velocidadAleteo;

            // Efecto de flotar (eje Y local). La función Seno crea un vaivén suave de arriba a abajo.
            float desplazamientoY = Mathf.Sin(tiempoOndeo * 1.5f) * fuerzaSubirBajar;
            posicionConFlote += new Vector3(0f, desplazamientoY, 0f);

            // Efecto de aleteo (rotación en eje Z). 
            float angulo = Mathf.Sin(tiempoOndeo) * fuerzaAleteo;

            // Aplico la oscilación del viento sobre la rotación original de la cara frontal.
            if (caraFrontal != null)
                caraFrontal.localRotation = rotInicialFrontal * Quaternion.Euler(0f, 0f, angulo);

            // MAGIA ANTI-CLIPPING: Si giramos ambas caras hacia el mismo lado, al estar una invertida, 
            // se atravesarían como unas tijeras. Al invertir el ángulo (-angulo), obligo a la cara trasera
            // a imitar exactamente el doblez de la frontal, manteniendo la ilusión de una sola tela 3D.
            if (caraTrasera != null)
                caraTrasera.localRotation = rotInicialTrasera * Quaternion.Euler(0f, 0f, -angulo);
        }

        // Finalmente, forzamos a que ambas mallas apliquen el movimiento calculado de este frame.
        ActualizarAmbasCaras(posicionConFlote);
    }

    // Método auxiliar para no repetir código. Mantiene ambas mallas pegadas como un sándwich.
    void ActualizarAmbasCaras(Vector3 nuevaPosicionLocal)
    {
        if (caraFrontal != null) caraFrontal.localPosition = nuevaPosicionLocal;
        if (caraTrasera != null) caraTrasera.localPosition = nuevaPosicionLocal;
    }

    // Método público que puede ser llamado por botones de UI, Eventos de Vuforia, o Timers.
    public void IniciarIzado()
    {
        if (puntoInicio != null) posicionLocalAncla = puntoInicio.localPosition;
        estaSubiendo = true;
    }
}