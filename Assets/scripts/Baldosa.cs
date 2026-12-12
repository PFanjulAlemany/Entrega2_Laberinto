using System.Collections.Generic;
using UnityEngine;

public class Baldosa : MonoBehaviour
{
    public List<Baldosa> puedoIr = new List<Baldosa>();
    public Baldosa anterior; 

}

//cada baldosa instanciada de un prefab tiene una lista de baldosas conectadas. 
// y su baldosa anterior