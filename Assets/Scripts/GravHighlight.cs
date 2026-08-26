using UnityEngine;

public class GravHighlight : MonoBehaviour
{
    [Header("Highlight Materials")]
    public Material highlightMaterial;

    [Header("Selected Material")]
    public Material selectedMaterial;

    private Renderer[] renderers;
    private Material[][] originalMaterials;

    private void Awake()
    {
        renderers =
            GetComponentsInChildren<Renderer>();

        originalMaterials =
            new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] =
                renderers[i].materials;
        }
    }

    // Yellow = currently looking at it
    public void SetHighlight(bool highlighted)
    {
        if (highlighted)
        {
            ApplyMaterial(highlightMaterial);
        }
        else
        {
            RestoreOriginal();
        }
    }

    // Green = currently selected
    public void SetSelected(bool selected)
    {
        if (selected)
        {
            ApplyMaterial(selectedMaterial);
        }
        else
        {
            RestoreOriginal();
        }
    }

    private void ApplyMaterial(Material material)
    {
        if (material == null)
            return;

        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] materials =
                renderers[i].materials;

            for (int j = 0; j < materials.Length; j++)
            {
                materials[j] = material;
            }

            renderers[i].materials = materials;
        }
    }

    private void RestoreOriginal()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].materials =
                originalMaterials[i];
        }
    }
}
