using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity;

    [SerializeField] private InputActionReference actionMover;

    [Header("Salto")]
    [SerializeField] private InputActionReference actionSaltar;
    public float fuerzaImpulso = 8f;
    [SerializeField] private float fuerzaSaltoTemporal = 10f;
    [SerializeField] private float duracionSaltoTemporal = 10f;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private Transform spawnPoint;

    private float fuerzaImpulsoOriginal;
    private Coroutine rutinaSaltoTemporal;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;
    private Animator animador;

    private Vector2 entradaX;
    private bool pendienteSalto;
    private bool estaTocandoSuelo;
    public float longitudRaycast = 1.2f;
    private float umbralCarrera = 0.1f;

    [Header("Puntuacion")]
    [SerializeField] private int puntos = 0;

    [Header("Salud")]
    [SerializeField] private int vidas = 3;
    public int Vidas => vidas;
    private Color colorOriginal;
    private bool vulnerable = true;
    [SerializeField, Min(0.01f)] private float segundosInvulnerable = 1f;

    [Header("Tiempo")]
    [SerializeField] private int tiempoEmpleado;
    [SerializeField, Min(1)] private int tiempoLimite = 100;

    private float tiempoInicio;
    private float tiempoReal;

    [Header("Canvas")]
    [SerializeField] private Canvas canvasInterfaz;
    private ControlHUD hud;

    private ControlDatosJuego controlDatosJuego;

    [Header("Audio")]
    [SerializeField] private AudioClip sonidoSalto;
    [SerializeField] private AudioClip sonidoVidas;

    private AudioSource sonido;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        fuerzaImpulsoOriginal = fuerzaImpulso;
    }

    void Start()
    {
        if (renderizador != null)
        {
            colorOriginal = renderizador.color;
        }
        else
        {
            Debug.LogError("El jugador no tiene asignado un renderizador");
        }

        tiempoInicio = Time.time;

        controlDatosJuego = ControlDatosJuego.Instancia;
        if (controlDatosJuego == null)
        {
            Debug.LogError("Añada Datos juego al nivel");
        }
        else
        {
            controlDatosJuego.ReiniciarPartido();
        }

        InicializaHud();
    }

    void Update()
    {
        entradaX = actionMover.action.ReadValue<Vector2>();
        SaltoJugador();
        AnimarJugador();
        ComprobarFinJuegoTiempo();
    }

    private void InicializaHud()
    {
        if (canvasInterfaz != null)
        {
            hud = canvasInterfaz.GetComponent<ControlHUD>();
        }
        else
        {
            Debug.LogError("Asigna el objeto Canvas con el componente ControlHUD al atributo Canvas del Jugador.");
        }

        if (hud != null)
        {
            hud.SetVidas(vidas);
            hud.SetTiempo(tiempoLimite);
            hud.SetPowerUp(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        }
        else
        {
            Debug.LogError("Asigna el objeto Canvas con el componente ControlHUD al atributo Canvas del Jugador.");
        }
    }

    private void ComprobarFinJuegoTiempo()
    {
        tiempoReal = Time.time - tiempoInicio;
        tiempoEmpleado = Mathf.FloorToInt(tiempoReal);
        int segundosRestantes = Mathf.CeilToInt(Mathf.Max(0, tiempoLimite - tiempoReal));
        hud.SetTiempo(segundosRestantes);

        if (tiempoEmpleado >= tiempoLimite)
        {
            FinJuego();
            return;
        }
    }

    private void SaltoJugador()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);

        estaTocandoSuelo = hit.collider != null;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;
        Debug.DrawRay(transform.position, Vector2.down * longitudRaycast, colorRayo);

        if (actionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo)
        {
            pendienteSalto = true;
        }
    }

    private void AnimarJugador()
    {
        if (animador == null)
        {
            return;
        }

        if (!estaTocandoSuelo)
        {
            animador.Play("JugadorSaltando");
        }
        else if (Mathf.Abs(fisica.linearVelocity.x) > umbralCarrera)
        {
            animador.Play("JugadorCorriendo");
        }
        else
        {
            animador.Play("JugadorParado");
        }
    }

    private void OnEnable()
    {
        if ((actionMover == null) || actionMover.action == null)
        {
            Debug.LogError("Asigna Mapa de acción Jugador/Mover en AccionMover");
            enabled = false;
            return;
        }
        actionMover.action.Enable();

        if ((actionSaltar == null) || actionSaltar.action == null)
        {
            Debug.LogError("Asigna Mapa de acción Jugador/Saltar en AccionSaltar");
            enabled = false;
            return;
        }
        actionSaltar.action.Enable();
    }

    private void OnDisable()
    {
        if (actionMover != null && actionMover.action != null)
        {
            actionMover.action.Disable();
        }

        if (actionSaltar != null && actionSaltar.action != null)
        {
            actionSaltar.action.Disable();
        }
    }

    private void FixedUpdate()
    {
        OrientarSprite();
        MoverJugador();
    }

    public void MoverJugador()
    {
        fisica.linearVelocity = new Vector2(entradaX.x * velocity, fisica.linearVelocity.y);

        if (pendienteSalto)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);
        }

        pendienteSalto = false;
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
        {
            return;
        }

        if (fisica.linearVelocity.x > 0)
        {
            renderizador.flipX = false;
        }
        else if (fisica.linearVelocity.x < 0)
        {
            renderizador.flipX = true;
        }
    }

    public void ReaparecerJugador()
    {
        if (spawnPoint == null)
        {
            Debug.LogError("El spawnpoint no puede ser nulo", this);
            enabled = false;
            return;
        }

        fisica.position = (Vector2)spawnPoint.position;
        fisica.linearVelocity = Vector2.zero;
    }

    public void IncrementarPuntos(int cantidad)
    {
        if (cantidad <= 0) return;

        puntos += cantidad;
        hud.SetPowerUp(GameObject.FindGameObjectsWithTag("PowerUp").Length - 1);
    }

    public void ActivarSaltoTemporal()
    {
        if (rutinaSaltoTemporal != null)
        {
            StopCoroutine(rutinaSaltoTemporal);
        }

        rutinaSaltoTemporal = StartCoroutine(AumentarSaltoTemporal());
    }

    private IEnumerator AumentarSaltoTemporal()
    {
        fuerzaImpulso = fuerzaSaltoTemporal;

        yield return new WaitForSeconds(duracionSaltoTemporal);

        fuerzaImpulso = fuerzaImpulsoOriginal;
        rutinaSaltoTemporal = null;
    }
    public void Morir()
    {
        vidas = 0;

        if (hud != null)
        {
            hud.SetVidas(vidas);
        }

        FinJuego();
    }

    public void QuitarVida()
    {
        if (!vulnerable) return;

        vidas--;

        if (sonidoVidas != null && sonido != null)
        {
            sonido.PlayOneShot(sonidoVidas);
        }

        hud.SetVidas(vidas);
        vulnerable = false;

        if (renderizador != null)
        {
            renderizador.color = Color.red;
        }

        if (Vidas <= 0)
        {
            FinJuego();
            return;
        }

        Invoke(nameof(HacerVulnerable), segundosInvulnerable);
    }

    private void HacerVulnerable()
    {
        vulnerable = true;

        if (renderizador != null)
            renderizador.color = colorOriginal;
    }

    private void FinJuego()
    {
        if (controlDatosJuego != null)
        {
            controlDatosJuego.GuardarResultado(false, 0);
        }
        else
        {
            Debug.LogError("Falta el objeto Control Datos Juego para guardar el resultado.");
        }

        SceneManager.LoadScene("FinNivel");
    }

    public void Victoria()
    {
        puntos = vidas * 100 + Mathf.Max(0, tiempoLimite - tiempoEmpleado);
        pendienteSalto = false;
        fisica.linearVelocity = Vector2.zero;

        controlDatosJuego.GuardarResultado(true, puntos);
        SceneManager.LoadScene("FinNivel");
    }
}