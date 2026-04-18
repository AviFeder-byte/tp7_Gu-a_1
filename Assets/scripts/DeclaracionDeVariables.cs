using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
         int vida = 100;
        float velocidad = 5.5f;
        string nombre = "Héroe";
        bool estaVivo = true;

        Debug.Log(vida);
        Debug.Log(velocidad);
        Debug.Log(nombre);
        Debug.Log(estaVivo);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
