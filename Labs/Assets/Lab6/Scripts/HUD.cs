using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

public class HUD : MonoBehaviour
{
    [SerializeField] private float timerValue = 60;

    private VisualElement root;
    private Label timerLabel;
    private VisualElement heartContainer;

    [SerializeField] private VisualTreeAsset heartUIElement;
    private List<VisualElement> heartsList;

    private IEnumerator timerCountdown;


    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        timerLabel = root.Q<Label>("timer");
        heartContainer = root.Q<VisualElement>("heart-container");

        heartsList = new List<VisualElement>();

        timerCountdown = TimerCountdown(timerValue, timerLabel);
        StartCoroutine(timerCountdown);

    }
    

    public void AddHeart()
    {
        VisualElement newHeart = heartUIElement.Instantiate();

        heartContainer.Add(newHeart);

        heartsList.Add(newHeart);
    }

    public void RemoveHeart()
    {
        if (heartsList.Count > 0)
        {
            VisualElement heartToRemove = heartsList[0];
            heartsList.RemoveAt(0);
            heartContainer.Remove(heartToRemove);
        }
    }

    private IEnumerator TimerCountdown(float timerValue, Label timerLabel)
    {
        float timePassed = 0f;
        while (timePassed < timerValue)
        {
            timePassed += Time.deltaTime;

            int timeLeftInt = (int) (timerValue - timePassed);

            if (timeLeftInt > 0)
            {
                string timeLeftString = timeLeftInt.ToString();

                timerLabel.text = "Time: " + timeLeftString;
            }
            else
            {
                timerLabel.text = "Time's Up!";
            }
            

            
            yield return null;
        }
    }
}
