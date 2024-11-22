using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaColorChange : MonoBehaviour
{
    [SerializeField] private SpriteRenderer lavaSprite;
    private float currentGreen = 0f;
    private float colorChangeRate = 0.001f;

    private void Update()
    {
        float greenVal = 0.259f;
        if (currentGreen > greenVal)
        {
            greenVal = currentGreen;
        }
        lavaSprite.color = new Color(1f, greenVal, 0f);

        currentGreen += colorChangeRate;

        if (currentGreen > 0.58f || currentGreen < 0.001f)
        {
            colorChangeRate = (colorChangeRate * -1f);
        }
    }
}
