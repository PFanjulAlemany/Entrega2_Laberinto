
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

public class MaquinaExploracion : MonoBehaviour
{
    [SerializeField] private InputAction start; 
    private Baldosa inicial; 
    private Baldosa final; 
    private List<Baldosa> allBaldosas;
    [SerializeField] private GeneradorLaberinto generadorLaberinto; 
    void Start()
    {
        start.Enable();

        inicial = generadorLaberinto.inicio;  
        final = generadorLaberinto.fin;  
        allBaldosas = generadorLaberinto.allBaldosas;
    }


    void Update()
    {
        if(start.triggered)
        {
            buscarSolucion(inicial, final);
        }
    }

   Baldosa buscarSolucion(Baldosa inicial, Baldosa final)
    {
        if(inicial && final)
        {
            List<Baldosa> pendientes = new List<Baldosa>();
            Baldosa actual; 

            actual = inicial; 
            if(actual== final)
            {
                return actual; 
            }  
            else
            {
                actual.buscarBaldosasCercanas();
                pendientes.Concat(actual.puedoIr);
            }
        } 

        return null; 
    }

    
}
