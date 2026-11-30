using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public static class ListExtensions
{

    public static void Shuffle<T>(this IList<T> list)
    {
        //Debug.Log("List before shuffling: " + string.Join(", ", list));
        
        Debug.Log("Count " + list.Count);
        
        Model.Instance.PrintBoard();
        
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
        
        Model.Instance.PrintBoard();
        //Debug.Log("List after shuffling: " + string.Join(", ", list));
    }
}