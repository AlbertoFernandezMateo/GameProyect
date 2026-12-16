using System.Collections;
using UnityEngine;

public class PlataformaIntermitente : MonoBehaviour
{
    public float TiempoVisible = 2f;
    public float TiempoInvisible = 2f;

    private Renderer[] renderizadores;
    private Collider2D[] colisionadores;

    void Start()
    {
        renderizadores = GetComponentsInChildren<Renderer>(true);
        colisionadores = GetComponentsInChildren<Collider2D>(true);

        StartCoroutine(GhostRoutine());
    }

    IEnumerator GhostRoutine()
    {
        while (true)
        {
            CambiarEstado(true);
            yield return new WaitForSeconds(TiempoVisible);

            CambiarEstado(false);
            yield return new WaitForSeconds(TiempoInvisible);
        }
    }

    private void CambiarEstado(bool visible)
    {
        foreach (Renderer renderizador in renderizadores)
        {
            renderizador.enabled = visible;
        }

        foreach (Collider2D colisionador in colisionadores)
        {
            colisionador.enabled = visible;
        }
    }
}