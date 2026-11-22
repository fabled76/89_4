using UnityEngine;

namespace Game894
{
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract(InteractionController interactor);
        void Interact(InteractionController interactor);
    }
}
