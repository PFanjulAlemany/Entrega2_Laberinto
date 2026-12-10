
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GeneradorLaberinto : MonoBehaviour
{
    [SerializeField] private GameObject personaje; 
    [SerializeField] private Baldosa baldosaOriginal; 

    [SerializeField] private Material matInicial;
    [SerializeField] private Material matFinal;
    public List<Baldosa> solucion = new List<Baldosa>();
    
    
    [SerializeField]private  int alto = 200;
    [SerializeField]private  int ancho = 200; 

    public List<Baldosa> allBaldosas;
    public Baldosa inicio;
    public Baldosa fin;
    void Start()
    {
        allBaldosas = new List<Baldosa>();
        for(int i=0; i<ancho; i++)
        {
            for(int j=0; j<alto; j++)
            {
                if(Random.Range(0,100)>25)
                {
                    Baldosa nueva = Instantiate(baldosaOriginal);
                    nueva.transform.position = new Vector3(i,0,j);
                    allBaldosas.Add(nueva);
                }
            }
        }
        for(int i=0; i<allBaldosas.Count; i++) allBaldosas[i].buscarBaldosasCercanas();
        //generar una matriz de baldosas en el escenario     
        // eliminar algunas baldosas para que sea un laberinto 
        // Ejecutar "buscarBaldosasCercanas" en cada una 

        // Elegir una baldosa de inicio (al azar)
        inicio = allBaldosas[Random.Range(0, allBaldosas.Count)];
        Renderer inicioRenderer = inicio.GetComponent<Renderer>();
        inicioRenderer.material = matInicial;  

        // Elegir una baldosa de fin (al azar)
        fin = allBaldosas[Random.Range(0, allBaldosas.Count)];
        Renderer finRenderer = fin.GetComponent<Renderer>();
        finRenderer.material = matFinal;  


        //lanzar la ExploracionDeEstados
            // obtendre el camino
        Estado solucion = ExplorarEstados(inicio, fin);
        // Mostrar camino

    StartCoroutine(MostrarCamino());
    }
    void Update()
    {
        
    }

    private IEnumerator MostrarCamino()
    {
        // Bucle por la lista de la solucion    
        for(int i=0; i<solucion.Count; i++)
        {
            // Mover el personaje a las coordenadas de la baldosa    
            // Esperar
            yield return new WaitForSeconds(1);
        }
    }

    Estado ExplorarEstados(Baldosa inicio, Baldosa fin)
    {
        //crear lista pendientes
        //añadir inicialmente solo "inicio"
        //mientras queden estados en pendientes
        //...
              
        //si se acaba la lista de pendientes sin llegar al final, no hay solucion
        return null;                                      
    }

    
}
