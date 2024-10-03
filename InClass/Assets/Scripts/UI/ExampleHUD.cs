using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
using UnityEngine.UIElements; // Allows us to write UIToolkit code

public class ExampleHUD : MonoBehaviour
{
    // Unity variables are private by default
    [SerializeField] private string areaName = "Default";

    private VisualElement root; // The element at the root of our UI Document hierarchy
    private Label areaNameLabel;
    private VisualElement starContainer;

    [SerializeField] private VisualTreeAsset starUIElement; // The UI document of our star image
    private List<VisualElement> starsList; // Keeps references to all of our star VisualElements, so we can remove them

    private void Start()
    {
        // A bit special, our way to get root visual element in out UI document hierarchy
        root = GetComponent<UIDocument>().rootVisualElement;

        // We get our VisualElement refs by querying (Q<T>(...)) for them
        // We can use Query instead of Q to find ALL matching elements of a given type
        areaNameLabel = root.Q<Label>("area-name");
        starContainer = root.Q<VisualElement>("star-container");

        // Initialize starsList
        starsList = new List<VisualElement>();

        // Set our area name label
        areaNameLabel.text = areaName;

    }

    public void AddStar()
    {
        // Instantiate a star visual element by copying the referenced "UI prefab" (VisualTreeAsset)
        VisualElement newStar = starUIElement.Instantiate();

        // Add the star VisualElement to starContainer as a child element
        // newStar becomes a child of the starContainer element
        starContainer.Add(newStar);

        // Keep a reference to the new star, so we can remove it later
        starsList.Add(newStar);
    }

    public void RemoveStar()
    {
        // If there are any stars
        if (starsList.Count > 0)
        {
            // Find a star in the list to remove
            VisualElement starToRemove = starsList[0];
            starsList.RemoveAt(0); // Remove whatever element is at index 0 of starsList
            starContainer.Remove(starToRemove); // Remove the star from our UI hierarchy
        }
    }
}
