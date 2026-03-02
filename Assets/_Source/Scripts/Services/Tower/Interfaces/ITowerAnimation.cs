using System.Collections.Generic;
using _Source.Scripts.Services.Elements;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Source.Scripts.Services.Tower.Interfaces
{
    public interface ITowerAnimation
    {
        UniTask PlayAdd(Element element, Vector2 to);
        UniTask PlayRemove(Element element, Vector2 to);
        UniTask PlayCollapse(IReadOnlyList<(RectTransform rect, Vector2 to)> moves);
    }
}