using UnityEngine;

public interface IInteractable
{
    string Prompt { get; }
    bool CanInteract(GameObject interactor);
    void Interact(GameObject interactor);
    void OnInteractEnter(GameObject interactor);
    void OnInteractExit(GameObject interactor);
} 