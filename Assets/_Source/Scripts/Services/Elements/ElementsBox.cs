using _Source.Scripts.Services.Elements.Interfaces;
using UnityEngine;

namespace _Source.Scripts.Services.Elements
{
    public abstract class ElementsBox : MonoBehaviour, IElementContainer
    {
        public abstract void OnElementPicked(Element element, int slotIndex);
        public abstract void OnElementReleased(Element element, int slotIndex, bool success);
    }
}