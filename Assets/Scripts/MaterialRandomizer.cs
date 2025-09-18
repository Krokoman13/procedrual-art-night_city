using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
class RandomMaterial
{
    public Material material; // The material to apply
    public float weight; // The weight for random selection
}

public class MaterialRandomizer : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private List<RandomMaterial> materials; 

    public void RandomizeMaterial()
    {
        if (materials.Count == 0 || targetRenderer == null)
        {
            Debug.LogWarning("Materials list is empty or target renderer is not assigned.");
            return;
        }

        float totalWeight = 0f;
        foreach (var mat in materials)
        {
            totalWeight += mat.weight;
        }

        float randomValue = UnityEngine.Random.Range(0, totalWeight);
        float cumulativeWeight = 0f;
        foreach (var mat in materials)
        {
            cumulativeWeight += mat.weight;
            if (randomValue <= cumulativeWeight)
            {
                targetRenderer.material = mat.material;
                return;
            }
        }
    }
}
