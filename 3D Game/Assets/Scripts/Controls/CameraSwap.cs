using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;



public class CameraSwap : MonoBehaviour
{
    [SerializeField] private List<GameObject> cameras;
    private int cameraNum = 0;

    public void Awake()
    {
        if (cameras.Count > 0)
        {
            for (int i = 0; i < cameras.Count; i++)
            {
                cameras[cameraNum].SetActive(false);
            }
            cameras[0].SetActive(true);
        }
        
    }

    public void SwapCamera()
    {
        if (cameras.Count > 0)
        {
            cameras[cameraNum].SetActive(false);
            cameraNum = (cameraNum + 1) % cameras.Count;
            cameras[cameraNum].SetActive(true);
        }
    }
}
