
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class MaquinaExploracion : MonoBehaviour
{
    [SerializeField] private InputAction start;
    [SerializeField] private GeneradorLaberinto generadorLaberinto;  
    
    void Start()
    {
        start.Enable();
    }
    void Update()
    {
        if(start.triggered)
        {
            List<Baldosa> camino = BuscarSolucion(generadorLaberinto.inicio, generadorLaberinto.fin);

            if(camino != null)
            {
                Debug.Log("solucion encontrada");
                generadorLaberinto.solucion = camino; 
                StartCoroutine(generadorLaberinto.MostrarCamino());
            }
            else
            {
                Debug.Log("no hay solution");
            }
        }
    }

   List<Baldosa> BuscarSolucion(Baldosa inicio, Baldosa fin)
    {
        List<Estado> estadosPorExplorar = new List<Estado>();
        List<Baldosa> visitadas = new List<Baldosa>();

        estadosPorExplorar.Add(new Estado(inicio, fin));
        visitadas.Add(inicio);

        while(estadosPorExplorar.Count > 0)
        {
            //buscar el que tiene menor distancia
            int mejor=0; 
            for(int i=0; i<estadosPorExplorar.Count; i++)
            {
                if(estadosPorExplorar[i].total < estadosPorExplorar[mejor].total)
                    mejor = i;     
            }

            Estado estadoActual = estadosPorExplorar[mejor];
            estadosPorExplorar.RemoveAt(mejor);//removeat equivalnte a shift en js. 

            //Victoria?
            if(estadoActual.baldosa == fin)
            {
                return ReconstruirCamino(estadoActual);
            }

            //generar estados
            for(int i = 0; i < estadoActual.baldosa.puedoIr.Count; i++)
            {
                Baldosa vecina = estadoActual.baldosa.puedoIr[i];

                if (!visitadas.Contains(vecina))
                {
                    visitadas.Add(vecina);
                    estadosPorExplorar.Add(new Estado(vecina,fin, estadoActual));
                }
            }
        }

        return null; //no hay camino
    }

    List<Baldosa> ReconstruirCamino(Estado final)
    {
        List<Baldosa> camino = new List<Baldosa>();
        Estado actual = final; 

        while(actual != null)
        {
            camino.Add(actual.baldosa);
            actual = actual.anterior; 
        }

        camino.Reverse();
        return camino; 
    }

    
}
