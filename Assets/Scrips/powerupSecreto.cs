using UnityEngine;

public class PowerUpSecretoTP : MonoBehaviour
{
    [SerializeField] private Transform destinoTeletransporte;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (destinoTeletransporte == null)
        {
            Debug.LogWarning("Asigna el destino de teletransporte en el Inspector.");
            return;
        }

        Rigidbody2D fisicaJugador = collision.GetComponent<Rigidbody2D>();

        if (fisicaJugador == null)
        {
            Debug.LogWarning("El jugador no tiene un Rigidbody2D.");
            return;
        }

        fisicaJugador.position = (Vector2)destinoTeletransporte.position;
        fisicaJugador.linearVelocity = Vector2.zero;

        Destroy(gameObject);
    }
}