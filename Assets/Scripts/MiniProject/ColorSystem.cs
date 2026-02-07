using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorSystem : MonoBehaviour
{
    public int currentColorIndex = 0;
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void UpdateColor(int newIndex, Color newColor)
    {
        currentColorIndex = newIndex;
        meshRenderer.material.color = newColor;
        Debug.Log("Đã đổi sang màu số: " + newIndex);
    }
}