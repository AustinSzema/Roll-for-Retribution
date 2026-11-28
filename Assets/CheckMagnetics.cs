using System;
using UnityEngine;

public class CheckMagnetics : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Weapon weapon = other.GetComponent<Weapon>();
        if (weapon != null)
        {
            /*weapon.isIsRange = true;*/
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Weapon weapon = other.GetComponent<Weapon>();
        if (weapon != null)
        {
            /*weapon.isIsRange = false;*/
        }
    }
}
