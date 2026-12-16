using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class ControlEnemigoPausa : MonoBehaviour
{

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private Vector2 posicionFinal;
    [SerializeField] private float tolerancia = 0.01f;

    private bool movimientoHorizontal = true;
    private bool movimientoCorrutina =   false;
    private bool quieto = true;



    [Header("Mirada")]
    [SerializeField] private float esperaEntreFlips = 0.3f;

    private Rigidbody2D fisica;
    private SpriteRenderer sprite;
    private Animator animador;

    private Vector2 posicionInicial;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
    }

    private void Start()
    {
        posicionInicial = fisica.position;
        PatrullaBasica();
    }
    private void PatrullaBasica()
    {
        Vector2 posicionObjetivo;
        if (velocidad <= 0)
        {
            return;
        }

        if (movimientoHorizontal)
        {
            posicionObjetivo = posicionFinal;
        }
        else
        {
            posicionObjetivo = posicionInicial;
        }

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia) //comprobamos que la posicion objetivo es menor o igual que la tolerancia que hemos creado
        {

            movimientoHorizontal = !movimientoHorizontal;
            posicionObjetivo = movimientoHorizontal ? posicionFinal : posicionInicial;
        }
        
        if(!movimientoCorrutina)
        {
            movimientoCorrutina = true;
            StartCoroutine(EsperarYPatrullar(posicionObjetivo));
        } 
    }

    private System.Collections.IEnumerator EsperarYPatrullar(Vector2 posicionObjetivo)
    {
        float tiempoDesdePausa = 0f;
        float pausaCada = Random.Range(1f, 3f);      // se interrumpe cada 1 - 3 s
        float duracionPausa = Random.Range(5f, 10f);

        while (Vector2.Distance(fisica.position, posicionObjetivo) > tolerancia)
        {
            quieto = false;
            if (tiempoDesdePausa >= pausaCada)
            {
                tiempoDesdePausa = 0f;
                quieto = true;
                yield return new WaitForSeconds(Random.Range(1f, 2f));
                sprite.flipX = !sprite.flipX;
                yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
                sprite.flipX = !sprite.flipX;
                quieto = false;
                continue;
            }

            OrientarSprite();
            fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
            tiempoDesdePausa += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // Espera aleatoria al llegar al destino
        quieto = true;
        yield return new WaitForSeconds(Random.Range(1f, 2f));
        sprite.flipX = !sprite.flipX;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        sprite.flipX = !sprite.flipX;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        sprite.flipX = !sprite.flipX;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        quieto = false;
        movimientoHorizontal = !movimientoHorizontal;
        movimientoCorrutina = false;
        PatrullaBasica();
    }

    private void OrientarSprite()
    {
        if (sprite == null)
        {
            return;
        }

        if (posicionInicial.x != posicionFinal.x)
        {
            if (movimientoHorizontal)
            {
                sprite.flipX = false;

            }
            else
            {
                sprite.flipX = true;
            }

        }
 

    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player"))
            return;

        if (colision.gameObject.TryGetComponent(out MovimientoJugador jugador))
            jugador.QuitarVida();
    }
}