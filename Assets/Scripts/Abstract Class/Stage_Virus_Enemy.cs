using UnityEngine;

public class Stage_Virus_Enemy : MonoBehaviour
{
    [Header("Referencias Visuales")]
    public Renderer rendererH;
    public Renderer rendererN;

    [Header("Configuración")]
    public float velocidadAtaque = 5f;

    // Variables para controlar la intensidad de animación
    private float velocidadRotacion = 30f; // Grados por segundo
    private float frecuenciaLatido = 3f;   // Veces por segundo
    private float fuerzaLatido = 0.2f;     // 20% del tamaño original

    public AudioClip audioMuerte;

    // Estados internos
    private bool estaAtacando = false;
    private Vector3 escalaOriginal;
    private int tipoAnimacion; // 0=Nada, 1=Rotar, 2=Latir, 3=Vibrar

    // Referencia al GameManager
    private GameManager gameManager;

    void Start()
    {
        gameManager = GameManager.Instance;
        escalaOriginal = transform.localScale;

        // 1. Decidir animación aleatoria al nacer
        tipoAnimacion = Random.Range(0, 4);

        // 2. Orientarse hacia el jugador
        if (Camera.main != null)
            transform.LookAt(Camera.main.transform);
    }

    public void ConfigurarColores(Color colorH, Color colorN)
    {
        if (rendererH != null) rendererH.material.color = colorH;
        if (rendererN != null) rendererN.material.color = colorN;
    }

    void Update()
    {
        if (estaAtacando)
        {
            ComportamientoAtaque();
        }
        else
        {
            ComportamientoIdle();
        }
    }

    void ComportamientoIdle()
    {
        // 1. ROTAR
        if (tipoAnimacion == 1 || tipoAnimacion == 3)
        {
            transform.Rotate(new Vector3(10, 20, 5) * Time.deltaTime * 1.2f);
        }

        // 2. LATIR / VIBRAR
        if (tipoAnimacion == 2 || tipoAnimacion == 3)
        {
            float factor = Mathf.Sin(Time.time * frecuenciaLatido) * fuerzaLatido;
            transform.localScale = escalaOriginal * (1f + factor);
        }
    }

    void ComportamientoAtaque()
    {
        if (Camera.main != null)
        {
            Vector3 direccion = Camera.main.transform.position - transform.position;

            // Mover al enemigo
            transform.position += direccion.normalized * velocidadAtaque * Time.deltaTime;

            // Distancia de impacto (Kamikaze exitoso contra el jugador)
            if (Vector3.Distance(transform.position, Camera.main.transform.position) < 0.15f)
            {
                // Aquí podrías restar vida al jugador antes de destruir
                Destroy(gameObject);
            }
        }
    }

    // ---------------------------------------------------------
    //  SECCIÓN MODIFICADA: INTERACCIÓN DEL JUGADOR
    // ---------------------------------------------------------
    private void OnMouseDown()
    {
        // 1. VALIDACIÓN MAESTRA:
        // Consultamos al script estático Stage_Virus si tenemos permiso para interactuar.
        // Si es 'false' (estamos en diálogo o pausa), ignoramos el clic completamente.
        if (!Stage_Virus.SePuedenExplotarVirus) return;

        // 2. Lógica original: Si está atacando, ¿es inmortal?
        // (Tal como lo tenías: si está atacando, return. Si quieres poder salvarte, borra esta línea)
        if (estaAtacando) return;

        // 3. Ejecutar Muerte del Virus

        // Sonido
        if (gameManager != null && audioMuerte != null)
            gameManager.ReproducirSFX(audioMuerte);

        // Partículas (Opcional: Si tienes un prefab de explosión, instáncialo aquí)
        // Instantiate(prefabExplosion, transform.position, Quaternion.identity);

        // Destruir objeto
        Destroy(gameObject);
    }

    public void IniciarAtaqueKamikaze()
    {
        estaAtacando = true;
    }
}