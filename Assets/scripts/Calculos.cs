using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{
    public int num1 = 0;
    public int num2 = 0;
    public int resultado;

    void Start()
    {
        resultado = num1 + num2;
        Debug.Log(resultado);
    }

    void Update()
    {
        
    }
}
