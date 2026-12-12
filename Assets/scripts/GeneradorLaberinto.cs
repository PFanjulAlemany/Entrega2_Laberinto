
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorLaberinto : MonoBehaviour
{
    [SerializeField] private GameObject personaje; 
    [SerializeField] private Baldosa baldosaOriginal; 
    [SerializeField] private Material matInicial;
    [SerializeField] private Material matFinal;

    [SerializeField]private  int alto = 40;
    [SerializeField]private  int ancho = 30; 

    public List<Baldosa> solucion = new List<Baldosa>();
    public List<Baldosa> allBaldosas;
    public Baldosa inicio;
    public Baldosa fin;
    [SerializeField] int missingTiles = 25;
    
    void Start()
    {
        allBaldosas = new List<Baldosa>();
        List<Baldosa> rejilla = new List<Baldosa>();

        for(int i=0; i<ancho; i++)
        {
            for(int j=0; j<alto; j++)
            {
                if(Random.Range(0,100)>missingTiles)
                {
                    Baldosa nueva = Instantiate(baldosaOriginal);
                    nueva.transform.position = new Vector3(i,0,j);
                    allBaldosas.Add(nueva);
                    rejilla.Add(nueva);
                }
                else
                {
                    rejilla.Add(null);
                }
            }
        }

        for(int i=0; i<ancho; i++)
        {
            for(int j=0; j<alto; j++)
            {
                int pos = i * alto +j;
                if(rejilla[pos] == null) continue;

                if(i + 1 < ancho && rejilla[pos + alto] != null) rejilla[pos].puedoIr.Add(rejilla[pos + alto]);
                if(i - 1 >= 0 && rejilla[pos - alto] != null) rejilla[pos].puedoIr.Add(rejilla[pos - alto]);
                if(j + 1 < alto && rejilla[pos + 1] != null) rejilla[pos].puedoIr.Add(rejilla[pos + 1]);
                if(j - 1 >= 0 && rejilla[pos - 1] != null) rejilla[pos].puedoIr.Add(rejilla[pos - 1]);
            }
        }

        inicio = allBaldosas[Random.Range(0, allBaldosas.Count)];
        do
        {
            fin = allBaldosas[Random.Range(0, allBaldosas.Count)];
        } while (fin == inicio);

        inicio.GetComponent<Renderer>().material = matInicial;
        fin.GetComponent<Renderer>().material = matFinal;
    }
   
    public IEnumerator MostrarCamino()
    {
        // Bucle por la lista de la solucion    
        for(int i=0; i<solucion.Count; i++)
        {
            // Mover el personaje a las coordenadas de la baldosa    
            // Esperar
            personaje.transform.position = solucion[i].transform.position + Vector3.up;
            yield return new WaitForSeconds(0.2f);
        }
    }
}
