using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Baldosa : MonoBehaviour
{
    public List<Baldosa> puedoIr = new List<Baldosa>();
    private float posX;
    private float posZ; 
    public Baldosa anterior; 

    public void buscarBaldosasCercanas()
    {
        //buscar todas las baldosas de la escena

        Baldosa[] baldosas = FindObjectsByType<Baldosa>(FindObjectsSortMode.None);
        //recorrer la lista de todas

        for(int i=0; i<baldosas.Length; i++)
        {
            //ignorar si soy yo mismo
            if(baldosas[i]==this) continue;
            //medir la distancia hasta mi
            float distancia = Vector3.Distance(this.transform.position, baldosas[i].transform.position);
            //si está cerca
            if(distancia<=1)
            {
                //añadir a la lista puedoIr
                puedoIr.Add(baldosas[i]);
            }
        }
    }
    void Start()
    {
        posX = transform.position.x; 
        posZ = transform.position.z; 
    }

    void Update()
    {
                
    }
    Vector2 posicion()
    {
        return new Vector2(posX, posZ);
    }
}

//cada baldosa instanciada de un prefab tiene una lista de baldosas conectadas. 
// y una funcion que devuelve su posicion en vector2. 