using System;
using UnityEngine;

public class GizmoSphere : GizmoVisual
{
    [SerializeField] private float radius = 0.25f;
    
    protected override void DrawSolidMesh()
    {
        Gizmos.DrawSphere(transform.position + offset, radius);
    }

    protected override void DrawWireMesh()
    {
        Gizmos.DrawWireSphere(transform.position + offset, radius);
    }
}
