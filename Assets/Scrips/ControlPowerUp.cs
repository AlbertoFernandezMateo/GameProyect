using UnityEngine;

public class ControlPowerUp : MonoBehaviour
{
    private ControlHUD hud;
    [SerializeField] private bool activarSaltoTemporal;
    [SerializeField] private int puntos = 0;
    [SerializeField] private AudioClip recogerSonido;

    [SerializeField, Range(1, 10)] private int cantidad = 2;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.IncrementarPuntos(cantidad);

            if (activarSaltoTemporal)
            {
                jugador.ActivarSaltoTemporal();
            }

            bool esUltimo = GameObject.FindGameObjectsWithTag("PowerUp").Length == 1;
            AudioSource audioJugador = jugador.GetComponent<AudioSource>();

            if (recogerSonido != null && audioJugador != null)
            {
                audioJugador.PlayOneShot(recogerSonido);
            }

            Destroy(gameObject);

            if (esUltimo)
            {
                jugador.Victoria();
            }
        }
        else
        {
            Debug.LogWarning("El objeto que colisiono no tiene el componente MovimientoJugador");
        }
    }
}