using System.Collections;
using UnityEngine;

public class sierraTrampa : MonoBehaviour
{
    public float tiempoActiva = 2f;
    public float tiempoParada = 2f;

    private Animator animador;
    private CircleCollider2D zonaDanio;

    void Start()
    {
        animador = GetComponent<Animator>();
        zonaDanio = GetComponent<CircleCollider2D>();

        if (animador == null || zonaDanio == null)
        {
            Debug.LogError("La sierra necesita Animator y Circle Collider 2D.", this);
            enabled = false;
            return;
        }

        zonaDanio.isTrigger = true;
        zonaDanio.enabled = false;

        StartCoroutine(CicloSierra());
    }

    IEnumerator CicloSierra()
    {
        while (true)
        {
            animador.speed = 1f;
            zonaDanio.enabled = true;
            yield return new WaitForSeconds(tiempoActiva);

            zonaDanio.enabled = false;
            animador.speed = 0f;
            yield return new WaitForSeconds(tiempoParada);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        MovimientoJugador jugador = collision.GetComponentInParent<MovimientoJugador>();

        if (jugador != null)
        {
            jugador.Morir();
        }
    }
}