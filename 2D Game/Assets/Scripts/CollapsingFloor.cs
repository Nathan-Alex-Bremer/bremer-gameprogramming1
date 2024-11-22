using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class CollapsingFloor : MonoBehaviour
{
    [SerializeField] private float fallDelay = 1f;
    [SerializeField] private float restoreDelay = 5f;

    [SerializeField] private GameObject platform;
    [SerializeField] private VisualEffect fallingParticles;
    private Rigidbody2D platformRigidbody;
    private Vector2 platformPosition;

    private bool hasActivated = false;

    private IEnumerator platformFallCoroutine; // A reference to our coroutine

    private void Start()
    {
        platformRigidbody = platform.GetComponent<Rigidbody2D>();
        platformPosition = platform.transform.position;
        fallingParticles.Stop();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !hasActivated)
        {
            hasActivated = true;
            platformFallCoroutine = PlatformCollapse();
            StartCoroutine(platformFallCoroutine);

        }
    }

    private IEnumerator PlatformCollapse()
    {
        fallingParticles.Play();
        yield return new WaitForSeconds(fallDelay);

        fallingParticles.Stop();
        platformRigidbody.bodyType = RigidbodyType2D.Dynamic;

        yield return new WaitForSeconds(restoreDelay);

        platformRigidbody.bodyType = RigidbodyType2D.Kinematic;
        // Move platform back to original position
        platform.transform.position = platformPosition;
        platformRigidbody.velocity = Vector2.zero;
        hasActivated = false;
    }

}
