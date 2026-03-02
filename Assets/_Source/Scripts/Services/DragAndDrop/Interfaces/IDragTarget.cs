using UnityEngine;

namespace _Source.Scripts.Services.DragAndDrop.Interfaces
{
    public interface IDragTarget
    {
        RectTransform Rect { get; }
        void OnBeginDrag();
        void OnEndDrag(bool droppedSuccessfully);
    }
}