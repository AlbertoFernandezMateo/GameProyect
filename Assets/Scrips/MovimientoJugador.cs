using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{

    [Header("Movimiento")]
    public float velocity;

    [SerializeField]private InputActionReference actionMover;

    [Header("Salto")]

    [SerializeField] private InputActionReference actionSaltar;
    public float fuerzaImpulso = 8f; // fuerza aplicada al saltar
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private Transform spawnPoint;





    private Rigidbody2D fisica; //Accedo a rigidbody y se si se ha pulsado una tecla 
    private SpriteRenderer renderizador;

    private Animator animador;

    private Vector2 entradaX;
    private bool pendienteSalto;
    private bool estaTocandoSuelo;
    public float longitudRaycast = 1.2f;
    private float umbralCarrera = 0.1f;

    private void Awake() //se ejecuta antes que el start y se ejecuta aunque no este activo
    {
        //Detengo el componente Rigitbody del player para modificar posteriormente su linearvelocity
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        entradaX = actionMover.action.ReadValue<Vector2>();

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);

         estaTocandoSuelo = hit.collider != null;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red; //Si esta tocando suelo es verde y si no toca suelo es rojo

        Debug.DrawRay(transform.position, Vector2.down * longitudRaycast, colorRayo);

        if (actionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo) //devuelve un true si se pulsa el boton espacio
        {
            pendienteSalto = true;
        }
        AnimarJugador();
        
    }

    private void AnimarJugador()
    {
        if (animador == null) //ponemos que no pueda ser nulo
        {
            return;
        }
        if (!estaTocandoSuelo) //si no toca suelo ejecuta la animacion de saltar
        {
            animador.Play("JugadorSaltando");
        }
        else if (Mathf.Abs(fisica.linearVelocity.x) > umbralCarrera)
        {
            animador.Play("JugadorCorriendo");
        }
        else 
            animador.Play("JugadorParado");
    }

    private void OnEnable()
    {
        //MOVER
        if ((actionMover == null) || actionMover.action == null)
        {
            Debug.LogError("Asigna Mapa de acción Jugador/Mover en AccionMover");
            enabled = false;
            return;
        }
        actionMover.action.Enable();

        //SALTAR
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


        //MOVER
        if (actionMover != null && actionMover.action != null)
        {
            actionMover.action.Disable();
        }


        //SALTAR
        if (actionSaltar != null && actionSaltar.action != null)
        {
            actionSaltar.action.Disable();
        }
    }

    private void FixedUpdate()
    {
        fisica.linearVelocity = new Vector2(entradaX.x * velocity, fisica.linearVelocity.y); // lo movemos en esta direccion a una determinada velocidad

        if (pendienteSalto)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse); //multiplicamos el vector2.up (es automaticamente (0,1) por la fuerza de impulso
        }

        pendienteSalto = false;


        OrientarSprite();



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
            Debug.LogError("El spawnpoint no puede ser nulo",this);
            enabled = false;
            return;
        }
        fisica.position = (Vector2)spawnPoint.position; //manda al jugador al spawnpoint
        fisica.linearVelocity = Vector2.zero; //si estaba andando le pone la velocidad a 0
    }


}
