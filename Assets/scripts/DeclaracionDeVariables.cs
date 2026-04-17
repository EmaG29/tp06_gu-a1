using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int EnteroUno = 3;
    public float FloatUno = 1.5f;
    public string StringUno = "hola";
    public bool BoolUno = true;

    // Start is called before the first frame update
    void Start()
    {
    
        Debug.Log(EnteroUno);
        Debug.Log(StringUno);
        Debug.Log(FloatUno);
        Debug.Log(BoolUno);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
