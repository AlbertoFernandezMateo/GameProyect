using UnityEngine;

public class EfectoParalax : MonoBehaviour
{

    [SerializeField, Range(0f, 1f)]
    private float factorHorizontal = 0.6f;
    [SerializeField] private Transform camara;

    [SerializeField] Vector3 ultimaPosicionCamara;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;
        if (camara == null)
        {
            Debug.LogError("Asigna una camara");
            enabled = false;
            return;
        }
        ultimaPosicionCamara = camara.position;
    }

    private void LateUpdate()
    {
        Vector3 cambioCamara = camara.position - ultimaPosicionCamara; //el personaje se mueve y la camara va "por detras" 
        transform.position += new Vector3(cambioCamara.x * factorHorizontal, cambioCamara.y, 0f); //transformamos el vector3 en vector2
        ultimaPosicionCamara = camara.position;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
