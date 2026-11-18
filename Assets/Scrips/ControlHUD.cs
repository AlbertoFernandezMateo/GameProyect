using TMPro;
using UnityEngine;

public class ControlHUD : MonoBehaviour
{
    public TMP_Text vidasTxt;
    public TMP_Text poweUpTxt;
    public TMP_Text tiempoTxt;



    private void Awake()
    {
        if (vidasTxt == null || poweUpTxt == null || tiempoTxt == null)
            Debug.LogError("Asigna los textos TMP del HUD al componente CotrolHUD");
    }
    public void SetVidas(int cantidad)
    {
        if (vidasTxt != null)
        {
            vidasTxt.text = "Vidas: " + cantidad;
        }

    }
    public void SetPowerUp(int cantidad)
    {
        if (poweUpTxt != null)
        {
            poweUpTxt.text = "Objetos: " + cantidad;
        }

    }
    public void SetTiempo(int segundosRestantes)
    {
        Debug.Log("Estableciendo tiempo" +  segundosRestantes);
        if (tiempoTxt == null) return;
        int minutos = segundosRestantes / 60;
        int seguntos = segundosRestantes % 60;
        tiempoTxt.text = minutos.ToString("00") + ":" + seguntos.ToString("00");
        Debug.Log("Tiempo restante" + tiempoTxt.text);
    }
}
