using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Dice : Weapon
{
    
    private void Start()
    {
        rb.AddForce(Random.onUnitSphere * 100f);
    }

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, GameManager.Instance.handPosition);

        if (distance < GameManager.Instance.snapRangeAroundHand) // TODO: this is dumb
        {
            transform.localScale = new Vector3(sizeInHandScale, sizeInHandScale, sizeInHandScale);
        }
        else
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
}
