using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class LowGravityZone : MonoBehaviour
{

    [SerializeField] private AudioMixer masterMixer;
    [SerializeField] private AudioMixerSnapshot normalSnapshot;
    [SerializeField] private AudioMixerSnapshot underwaterSnapshot;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayerGravityScale(1.5f);
            }

            underwaterSnapshot.TransitionTo(0.05f);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayerGravityScale(1.5f);
            }

            underwaterSnapshot.TransitionTo(0f); // This is ugly but it's the only way
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayerGravityScale(4f);
            }

            normalSnapshot.TransitionTo(0.05f);
        }
    }
}
