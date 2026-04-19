using UnityEngine;
using Vuforia;

// Script encargado de darle vida a los modelos 3D cuando Vuforia detecta un marcador.
// En lugar de simplemente aparecer de golpe, quería que el modelo tuviera una entrada épica, con físicas de rebote, partículas, y una rotación inactiva que reacciona a los bajos de la música de fondo.
public class AparicionEpica : MonoBehaviour
{
    [Header("Animación de Entrada")]
    // Uso una curva de animación para que el crecimiento ("Pop-in") no sea lineal y aburrido, sino que tenga un rebote natural.
    public AnimationCurve curvaRebote = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float duracionAparicion = 0.6f;
    private float tiempoActual = 0f;
    private Vector3 escalaFinal;
    private bool animando = false;

    [Header("Levitación Estilo Maqueta")]
    // Parámetros para mantener el modelo "vivo" mientras está en pantalla.
    public float alturaFlotacion = 0.05f;
    public float velocidadFlotacion = 2f;
    [Tooltip("Velocidad a la que gira normalmente sin música")]
    public float velocidadRotacion = 15f;

    private Vector3 posicionInicial;
    private ObserverBehaviour myTargetBehaviour;

    [Header("✨ Efectos Especiales")]
    public ParticleSystem particulasAparicion;
    [Tooltip("El 'Pop' o sonido corto al aparecer")]
    public AudioSource sonidoAparicion;

    [Header("🎵 Reactividad Musical (Giro)")]
    [Tooltip("La canción de fondo del edificio")]
    public AudioSource musicaEdificio;
    [Tooltip("Qué tan rápido va a girar extra cuando suene el bajo")]
    public float fuerzaDelGiro = 300f;
    public float suavizadoMusical = 10f;

    // Array para almacenar los datos del análisis de espectro (FFT) del audio.
    private float[] datosEspectro = new float[256];
    private float aceleracionGiroActual = 0f;

    void Awake()
    {
        // Guardo las proporciones originales del modelo antes de aplastarlo, para saber a qué tamaño debe regresar.
        escalaFinal = transform.localScale;
        posicionInicial = transform.localPosition;
        myTargetBehaviour = GetComponentInParent<ObserverBehaviour>();

        // Aplastamos el edificio desde el inicio para que esté escondido hasta que la cámara lo vea.
        transform.localScale = Vector3.zero;
    }

    void OnEnable()
    {
        // Me suscribo a los eventos de Vuforia para que el script escuche cuándo se encuentra o se pierde el marcador.
        if (myTargetBehaviour != null)
            myTargetBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    void OnDisable()
    {
        // Siempre es buena práctica desuscribirse para evitar fugas de memoria si el objeto se destruye.
        if (myTargetBehaviour != null)
            myTargetBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    // Este método es el cerebro que reacciona a la cámara de Vuforia.
    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        // Verifico si el marcador está siendo rastreado activamente por la cámara.
        bool loEstaViendo = (targetStatus.Status == Status.TRACKED || targetStatus.Status == Status.EXTENDED_TRACKED);

        if (loEstaViendo)
        {
            // Solo disparo la animación si el modelo está colapsado (evita reiniciar la animación si ya está visible).
            if (transform.localScale.x < 0.1f)
            {
                ReiniciarYEmpezarAparicion();
            }
        }
        else
        {
            // Si el usuario voltea la cámara a otro lado, escondo el modelo inmediatamente para el próximo escaneo.
            transform.localScale = Vector3.zero;
            animando = false;
        }
    }

    // Método que prepara y dispara toda la secuencia de efectos visuales y sonoros.
    public void ReiniciarYEmpezarAparicion()
    {
        transform.localScale = Vector3.zero;
        transform.localPosition = posicionInicial;
        tiempoActual = 0f;
        animando = true;

        if (particulasAparicion != null) particulasAparicion.Play();
        if (sonidoAparicion != null) sonidoAparicion.Play();
    }

    void Update()
    {
        float aceleracionDestino = 0f;

        // Si hay música sonando, analizamos el espectro de audio en tiempo real.
        if (musicaEdificio != null && musicaEdificio.isPlaying)
        {
            // Aplicamos una transformada rápida de Fourier (FFT) para separar las frecuencias del audio.
            musicaEdificio.GetSpectrumData(datosEspectro, 0, FFTWindow.BlackmanHarris);

            // Leemos las primeras bandas del espectro (donde suelen vivir los bajos y bombos de una mezcla).
            float bajos = datosEspectro[1] + datosEspectro[2] + datosEspectro[3];

            // Convertimos la intensidad de esos bajos en un multiplicador de velocidad de giro.
            aceleracionDestino = bajos * fuerzaDelGiro;
        }

        // Suavizamos la transición usando Lerp para que el giro visual responda a la música de forma fluida, no como un glitch errático.
        aceleracionGiroActual = Mathf.Lerp(aceleracionGiroActual, aceleracionDestino, Time.deltaTime * suavizadoMusical);

        // Fase 1: El modelo está apareciendo (Creciendo)
        if (animando)
        {
            tiempoActual += Time.deltaTime;
            float porcentaje = tiempoActual / duracionAparicion;

            // Multiplico la escala original por el valor actual de mi curva de animación.
            transform.localScale = escalaFinal * curvaRebote.Evaluate(porcentaje);

            if (porcentaje >= 1f)
            {
                // Aseguro que termine exactamente en su tamaño original para evitar errores de precisión por los decimales.
                transform.localScale = escalaFinal;
                animando = false;
            }
        }
        // Fase 2: El modelo ya apareció (Idle: Flotando y Girando al ritmo)
        else if (transform.localScale.x > 0.01f)
        {
            // 1. Flotación suave usando una función Seno para crear un movimiento cíclico de arriba a abajo.
            float nuevoY = posicionInicial.y + (Mathf.Sin(Time.time * velocidadFlotacion) * alturaFlotacion);
            transform.localPosition = new Vector3(transform.localPosition.x, nuevoY, transform.localPosition.z);

            // 2. Rotación: Sumamos la velocidad constante del modelo + el impulso dinámico generado por los bajos de la canción.
            float rotacionTotal = velocidadRotacion + aceleracionGiroActual;
            transform.Rotate(Vector3.up * rotacionTotal * Time.deltaTime, Space.Self);
        }
    }
}