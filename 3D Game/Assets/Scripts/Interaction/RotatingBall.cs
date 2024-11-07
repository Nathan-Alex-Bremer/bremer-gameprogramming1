using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// AN example script to show what using our IInteractable interface looks like
// You can add an interface even to a script that does things other than handle interaction
public class RotatingBall : MonoBehaviour, IInteractable
{
    [SerializeField] private float rotateSpeed = 60f;
    [SerializeField] private Material swapMaterial;
    [SerializeField] private MeshRenderer meshRenderer;

    private void Update()
    {
        // Rotate the ball around the up axis
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }

    // IInteractable implementation, fulfilling our "contract"
    public void Interact(CharacterInteractManager characterInteractManager, CharacterMovement character)
    {
        // When interacted with, swap our material
        meshRenderer.material = swapMaterial;
    }
}
