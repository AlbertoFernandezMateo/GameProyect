using UnityEngine;

public class LlaveAbrePuerta : MonoBehaviour
{
    [SerializeField] private Collider2D colliderPuerta;

    private bool recogida;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (recogida || !otro.CompareTag("Player"))
            return;

        recogida = true;

        if (colliderPuerta != null)
        {
            colliderPuerta.enabled = false;
        }

        gameObject.SetActive(false);
    }
}