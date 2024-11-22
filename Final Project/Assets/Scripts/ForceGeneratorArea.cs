using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForceGeneratorArea : MonoBehaviour
{
    [SerializeField] private Vector2 direction = Vector2.right;
    [SerializeField] private float force = 1.0f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerApplyForce(direction, force);
            }
        }
    }
}
