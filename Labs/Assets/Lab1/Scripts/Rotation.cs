using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour
{

    // Variables
    [SerializeField] private float rotation_speed = 1.0f;
    // [SerializeField] private Vector3 rotation = new Vector3(0.0f, 0.0f, 0.0f);

    // Start is called before the first frame update
    void Start()
    {
        // transform.rotation = rotation;
        Debug.Log("Initial rotation is: " + transform.eulerAngles);

    }

    // Update is called once per frame
    void Update()
    {
        float newRotZ = (rotation_speed * Time.deltaTime); // Since Rotate alters the existing position rather than setting a new one, it just needs the rotation speed rather than the previous position

        // Doesn't need to be assigned to anything apparently
        transform.Rotate(0.0f, 0.0f, newRotZ, Space.Self);

        Debug.Log("New rotation is: " + transform.eulerAngles);
    }
}
