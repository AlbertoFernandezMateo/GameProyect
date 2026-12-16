using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovilCoordenadas : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private Vector2 posicionFinal;
    [SerializeField, Min(0.01f)] private float distanciaEntreParadas = 2f;
    [SerializeField, Min(0f)] private float tiempoEnCadaParada = 1f;
    [SerializeField, Min(0.001f)] private float tolerancia = 0.01f;
    [SerializeField] private bool volverYEsperar = true;

    [Header("Activación")]
    [SerializeField] private string playerTag = "Player";

    private Rigidbody2D fisica;
    private Vector2 posicionInicial;

    private float longitudRecorrido;
    private float distanciaActual;
    private float distanciaObjetivo;
    private float direccion = 1f;
    private float tiempoRestante;

    private bool activada;                      
    private bool esperando;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        posicionInicial = fisica.position;
        longitudRecorrido = Vector2.Distance(posicionInicial, posicionFinal);

        distanciaActual = 0f;
        direccion = 1f;
        activada = false;
        esperando = false;

        CalcularSiguienteParada();
    }

    private void FixedUpdate()
    {
        if (!activada || velocidad <= 0f || longitudRecorrido <= tolerancia)
            return;

        if (esperando)
        {
            tiempoRestante -= Time.fixedDeltaTime;

            if (tiempoRestante > 0f)
                return;

            esperando = false;
            CalcularSiguienteParada();
        }

        Vector2 posicionObjetivo = Vector2.Lerp(
            posicionInicial,
            posicionFinal,
            distanciaObjetivo / longitudRecorrido
        );

        fisica.MovePosition(Vector2.MoveTowards(
            fisica.position,
            posicionObjetivo,
            velocidad * Time.fixedDeltaTime
        ));

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            distanciaActual = distanciaObjetivo;

            if (direccion > 0f && distanciaActual >= longitudRecorrido - tolerancia)
            {
                // Llegó al extremo final: vuelve hacia el inicio.
                direccion = -1f;
            }
            else if (direccion < 0f && distanciaActual <= tolerancia)
            {
                // Volvió al inicio.
                if (volverYEsperar)
                {
                    activada = false;
                    direccion = 1f;
                    return;
                }

                // Si no debe esperar, inicia otro recorrido.
                direccion = 1f;
            }

            esperando = true;
            tiempoRestante = tiempoEnCadaParada;
        }
    }

    private void CalcularSiguienteParada()
    {
        float paso = Mathf.Max(0.01f, distanciaEntreParadas);

        if (direccion > 0f)
        {
            distanciaObjetivo = Mathf.Min(
                distanciaActual + paso,
                longitudRecorrido
            );
        }
        else
        {
            distanciaObjetivo = Mathf.Max(
                distanciaActual - paso,
                0f
            );
        }
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (activada || !colision.gameObject.CompareTag(playerTag))
            return;

        foreach (ContactPoint2D contacto in colision.contacts)
        {
            if (contacto.normal.y < -0.5f)
            {
                activada = true;
                break;
            }
        }
    }
}