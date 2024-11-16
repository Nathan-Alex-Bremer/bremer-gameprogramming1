using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardGeneric : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerLoseLife();
            }
        }
    }
}
