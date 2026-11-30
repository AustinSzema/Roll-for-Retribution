using System;
using UnityEngine;

public class GizmoCube : GizmoVisual
{
    [SerializeField] private Vector3 size = Vector3.one;
    protected override void DrawSolidMesh()
    {
        Gizmos.DrawCube(transform.position + offset, size);
    }

    protected override void DrawWireMesh()
    {
        Gizmos.DrawWireCube(transform.position + offset, size);
    }
}
