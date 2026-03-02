using System.Collections.Generic;
using _Source.Scripts.Services.Elements;
using UnityEngine;

namespace _Source.Scripts.Services.Tower.Interfaces
{
    public interface ITowerDropCheck
    {
        bool CanAdd(Element element, IReadOnlyList<Element> currentStack, RectTransform towerArea, out string reason);

    }
}