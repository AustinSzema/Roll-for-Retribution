using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material[] randomMaterials;
    
    public void SetHeight(float height)
    {
        Debug.Log($"Height {height}");

        float newHeight = Remap(height, 0f, 7f, 0f, 20f);
        
        transform.localScale = new Vector3(transform.localScale.x, (int)(Mathf.RoundToInt(newHeight) * 5), transform.localScale.z);

        int materialIndex = Mathf.Clamp(Mathf.RoundToInt(height), 0, randomMaterials.Length-1);
        
        meshRenderer.material = randomMaterials[materialIndex];
    }
    
    float Remap(float value, float oldMin, float oldMax, float newMin, float newMax)
    {
        float t = Mathf.InverseLerp(oldMin, oldMax, value);
        return Mathf.Lerp(newMin, newMax, t);
    }
    
}
