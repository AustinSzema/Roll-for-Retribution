using System;
using UnityEngine;

public abstract class GizmoVisual : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] protected Color gizmoColor = Color.cyan;
    [SerializeField] protected bool drawWireframe = false;
    
    [Header("Transform Values")]
    [SerializeField] protected Vector3 offset = Vector3.zero;
    protected void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        if (drawWireframe)
        {
            DrawWireMesh();
        }
        else
        {
            DrawSolidMesh();
        }
    }

    protected abstract void DrawSolidMesh();

    protected abstract void DrawWireMesh();
}
