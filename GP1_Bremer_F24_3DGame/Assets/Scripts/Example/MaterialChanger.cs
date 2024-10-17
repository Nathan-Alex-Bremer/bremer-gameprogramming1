using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialChanger : MonoBehaviour
{
    private Material material; // The material we're going to access and change
    private int tintColorID; // The ID of the parameter we want to change

    private void Awake()
    {
        material = GetComponent<MeshRenderer>().material; // Gets a reference to the first material on the object's MeshRenderer

        // Get material property via reference ID
        tintColorID = Shader.PropertyToID("_TintColor");
    }

    private void Update()
    {
        // Calculate a color value that cycles over one second
        Color tintColor = new Color(1f, Time.time % 1f, 1f);

        // We have functions to set and get various shader parameter types
        material.SetColor(tintColorID, tintColor);
    }
}
