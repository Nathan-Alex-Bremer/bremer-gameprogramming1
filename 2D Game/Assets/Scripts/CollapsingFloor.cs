using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollapsingFloor : MonoBehaviour
{
    [SerializeField] private float fallDelay = 1f;
    [SerializeField] private float restoreDelay = 5f;

    [SerializeField] private GameObject platform;
    private Rigidbody2D platformRigidbody;
    private Vector2 platformPosition;

    private bool hasActivated = false;

    private IEnumerator platformFallCoroutine; // A reference to our coroutine

    private void Start()
    {
        platformRigidbody = platform.GetComponent<Rigidbody2D>();
        platformPosition = platform.transform.position;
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
        yield return new WaitForSeconds(fallDelay);

        platformRigidbody.bodyType = RigidbodyType2D.Dynamic;

        yield return new WaitForSeconds(restoreDelay);

        platformRigidbody.bodyType = RigidbodyType2D.Kinematic;
        // Move platform back to original position
        platform.transform.position = platformPosition;
        platformRigidbody.velocity = Vector2.zero;
        hasActivated = false;
    }

}
