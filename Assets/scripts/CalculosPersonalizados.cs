using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float Numero1;
    public float Numero2;
    public float ResultadoSuma;
    public float ResultadoResta;
    public float ResultadoMultiplicacion;
    public float ResultadoDivision;
    // Start is called before the first frame update
    void Start()
    {
        ResultadoSuma = Numero1 + Numero2;
        ResultadoResta = Numero1 - Numero2;
        ResultadoDivision = Numero1 / Numero2;
        ResultadoMultiplicacion = Numero1 * Numero2;
        Debug.Log("El resultado de la suma entre " + Numero1 + " y " + Numero2 + " es " + ResultadoSuma);
        Debug.Log("El resultado de la resta entre " + Numero1 + " y " + Numero2 + " es " + ResultadoResta);
        Debug.Log("El resultado de la multiplicación entre " + Numero1 + " y " + Numero2 + " es " + ResultadoMultiplicacion);
        Debug.Log("El resultado de la división entre " + Numero1 + " y " + Numero2 + " es " + ResultadoDivision);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
