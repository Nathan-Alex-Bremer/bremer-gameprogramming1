using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmissionPulse : MonoBehaviour
{

    private Material material;
    private int emissiveColorID;

    private void Awake()
    {
        material = GetComponent<MeshRenderer>().material;
        emissiveColorID = Shader.PropertyToID("_EmissiveColor");
    }
    
    private void Update()
    {
        Color baseColor = new Color(1f, 0f, 0f, 1f);
        float intensity = (Mathf.Sin(Time.time) + 2) * 3; // Sine of current time, but +2 so the range is (1, 3) instead of (-1, 1)
        Debug.Log(intensity);

        material.SetColor(emissiveColorID, baseColor * intensity);
    }
}
