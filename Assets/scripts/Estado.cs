using UnityEngine;

public class Estado 
{
    public Baldosa baldosa; 
    public Estado anterior; 

    public int pasos; 
    public float heuristica; 
    public float total; 

    public Estado(Baldosa baldosa, Baldosa fin, Estado anterior = null)
    {
        this.baldosa = baldosa; 
        this.anterior = anterior; 

        if(anterior == null) pasos = 0; 
        else pasos = anterior.pasos +1; 

        heuristica = Vector3.Distance(baldosa.transform.position, fin.transform.position);

        //total = heuristica; --Esto se llama Voraz, busca una solucion de forma muy rapida, pero a veces toma un camino más largo

        //A*--- recorrido + distancia estimada. equilibrado entre encontrar un camino corto y de forma rapida. 
        total = pasos + heuristica; 
    }
    
}
