using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaMovilCoordenadas : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity = 2f;
    public Vector2 posicionFinal;

    [SerializeField] private float tolerancia = 0.01f;
    [SerializeField] private bool volverYEsperar = true;

    [Header("Activación")]
    [SerializeField] private string playerTag = "Player";

    private Vector2 posicionInicial;
    private bool movimientoHaciaFinal = true;
    private bool activada = false;
    private Rigidbody2D fisica;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        posicionInicial = fisica.position;
        activada = false;
        movimientoHaciaFinal = true;
    }

    private void FixedUpdate()
    {
        if (!activada || velocity <= 0f)
        {
            return;
        }

        Vector2 posicionObjetivo = movimientoHaciaFinal ? posicionFinal : posicionInicial;

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            if (!movimientoHaciaFinal && volverYEsperar)
            {
                // Volvió a la posición inicial
                activada = false;
                movimientoHaciaFinal = true;
                return;
            }

            movimientoHaciaFinal = !movimientoHaciaFinal;
            posicionObjetivo = movimientoHaciaFinal ? posicionFinal : posicionInicial;
        }

        fisica.MovePosition(Vector2.MoveTowards(
            fisica.position,
            posicionObjetivo,
            velocity * Time.fixedDeltaTime
        ));
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag(playerTag))
        {
            return;
        }

        // Comprueba que el jugador está encima
        bool jugadorEncima = false;
        foreach (ContactPoint2D contacto in colision.contacts)
        {
            if (contacto.normal.y < -0.5f)
            {
                jugadorEncima = true;
                break;
            }
        }

        if (jugadorEncima)
        {
            activada = true;
            colision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D colision)
    {
        if (colision.gameObject.CompareTag(playerTag) && colision.transform.parent == transform)
        {
            colision.transform.SetParent(null);
        }
    }
}