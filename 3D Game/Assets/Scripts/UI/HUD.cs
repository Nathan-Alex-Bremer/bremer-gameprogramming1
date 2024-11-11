using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class HUD : MonoBehaviour
{
    private VisualElement root;
    private VisualElement heartContainer;
    private VisualElement starContainer;
    [SerializeField] private VisualTreeAsset heartUIElement;
    [SerializeField] private VisualTreeAsset starUIElement;

    private List<VisualElement> heartList;
    private List<VisualElement> starList;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        heartContainer = root.Q<VisualElement>("heart-container");
        starContainer = root.Q<VisualElement>("collectible-container");

        heartList = new List<VisualElement>();
        starList = new List<VisualElement>();

        GameState.Instance.onPlayerLostLife.AddListener(ReceivedOnPlayerLostLife);
        GameState.Instance.onPlayerRestoreLives.AddListener(ReceivedOnPlayerRestoreLives);
        GameState.Instance.onPlayerReceiveCollectible.AddListener(ReceivedOnPlayerGetCollectible);

        // TODO: This is probably the wrong way to do this
        // Initializing the player's heart count
        RestoreHearts();
    }

    private void OnDestroy()
    {
        GameState.Instance.onPlayerLostLife.RemoveListener(ReceivedOnPlayerLostLife);
        GameState.Instance.onPlayerRestoreLives.RemoveListener(ReceivedOnPlayerRestoreLives);
        GameState.Instance.onPlayerReceiveCollectible.RemoveListener(ReceivedOnPlayerGetCollectible);
    }

    public void ReceivedOnPlayerLostLife()
    {
        Debug.Log("HUD received lost life!");
        RemoveHeart();
    }

    public void ReceivedOnPlayerRestoreLives()
    {
        Debug.Log("HUD received restore lives!");
        RestoreHearts();
    }

    public void ReceivedOnPlayerGetCollectible()
    {
        Debug.Log("HUD received get collectible!");
        AddCollectible();
    }

    public void AddHeart()
    {
        VisualElement newHeart = heartUIElement.Instantiate();

        heartContainer.Add(newHeart);

        heartList.Add(newHeart);
    }

    public void AddCollectible()
    {
        VisualElement newStar = starUIElement.Instantiate();

        starContainer.Add(newStar);

        starList.Add(newStar);
    }

    public void RemoveHeart()
    {
        if (heartList.Count > 0)
        {
            VisualElement heartToRemove = heartList[0];
            heartList.RemoveAt(0);
            heartContainer.Remove(heartToRemove);
        }
    }
    
    public void RestoreHearts()
    {
        while (heartList.Count < GameState.Instance.GetPlayerLives())
        {
            AddHeart();
        }
    }
}
