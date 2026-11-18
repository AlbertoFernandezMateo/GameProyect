using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    private ControlHUD hud;
    [SerializeField] private int puntos = 0;


    [SerializeField, Range(1, 10)] private int cantidad = 2;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if(collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.IncrementarPuntos(cantidad);
            Destroy(gameObject);

        }
        else
        {
            Debug.LogWarning("El objeto que colisiono no tiene el componente MovimientoJugador");
        }
    }
}
