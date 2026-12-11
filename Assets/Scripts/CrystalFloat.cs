using UnityEngine;

public class CrystalFloat : MonoBehaviour
{
    public float velocidadGiro = 50f;
    public float alturaFlotacion = 0.2f;
    public float velocidadFlotacion = 2.5f;

    private Vector3 posicionInicial;

    private void Start()
    {
        posicionInicial = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up * velocidadGiro * Time.deltaTime, Space.World);

        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * velocidadFlotacion) * alturaFlotacion;
        transform.position = new Vector3(posicionInicial.x, nuevoY, posicionInicial.z);
    }
}