using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class VFXController : MonoBehaviour
{
    // Thie VisualEffect component we're controlling
    [SerializeField] private VisualEffect visualEffect;

    private void Start()
    {
        // Control our effect playback via code
        visualEffect.Stop(); // Equivalent to visualEffect.SendEvent("OnStop");
        visualEffect.Play(); // Equivalent to visualEffect.SendEvent("OnPlay");
    }

    private void Update()
    {
        visualEffect.SetFloat("Lifetime", (Time.time % 1f) + 1); // Setting the particle lifetime between 1 and 2
    }
}
