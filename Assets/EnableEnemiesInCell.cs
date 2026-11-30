using System;
using System.Collections.Generic;
using UnityEngine;

public class EnableEnemiesInCell : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemiesToEnable = new List<GameObject>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PlayerController>() != null)
        {
            foreach (GameObject enemy in enemiesToEnable)
            {
                enemy.SetActive(true);
            }
        }
    }
}
