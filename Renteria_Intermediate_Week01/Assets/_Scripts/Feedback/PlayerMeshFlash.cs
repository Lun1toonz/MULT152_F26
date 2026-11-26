using System.Collections;
using UnityEngine;

public class PlayerMeshFlash : MonoBehaviour
{
    public Renderer targetRenderer;
    public Color flashColor = Color.white;
    public float flashDuration = 0.1f;

    private Material[] materials;
    private Color[] originalColors;

    private void Start()
    {
        if (targetRenderer == null) return;

        materials = targetRenderer.materials;
        originalColors = new Color[materials.Length];

        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i].HasProperty("_BaseColor"))
            {
                originalColors[i] = materials[i].GetColor("_BaseColor");
            }
            else if (materials[i].HasProperty("_Color"))
            {
                originalColors[i] = materials[i].color;
            }
        }
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        if (targetRenderer == null) yield break;

        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i].HasProperty("_BaseColor"))
            {
                materials[i].SetColor("_BaseColor", flashColor);
            }
            else if (materials[i].HasProperty("_Color"))
            {
                materials[i].color = flashColor;
            }
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < materials.Length; i++)
        {
            if (materials[i].HasProperty("_BaseColor"))
            {
                materials[i].SetColor("_BaseColor", originalColors[i]);
            }
            else if (materials[i].HasProperty("_Color"))
            {
                materials[i].color = originalColors[i];
            }
        }
    }
}
