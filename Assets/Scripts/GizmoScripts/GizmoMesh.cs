using System;
using UnityEngine;

public class GizmoMesh : GizmoVisual
{
    [SerializeField] private Mesh mesh;
    [SerializeField] private Quaternion rotation = Quaternion.identity;
    [SerializeField] private Vector3 scale = Vector3.one;
    
    protected override void DrawSolidMesh()
    {
        Gizmos.DrawMesh(mesh, transform.position + offset, rotation, scale);
    }

    protected override void DrawWireMesh()
    {
        Gizmos.DrawWireMesh(mesh, transform.position + offset, rotation, scale);
    }
}
