using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre;
    public float alturaEnMetros;
    public int edad;
    public bool EsDonanteDeOrganos;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Mi nombre es " + nombre + ", tengo "+ edad + ", mido " + alturaEnMetros + " metros y es " + EsDonanteDeOrganos +" que soy donante de órganos.");
        
    }
    
    

    
}
