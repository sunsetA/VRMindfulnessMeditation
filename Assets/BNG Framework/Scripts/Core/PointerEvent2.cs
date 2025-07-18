using BNG;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
/*转为UTF-8*/
public class PointerEvent2 : PointerEvents
{
    public override void OnPointerClick(PointerEventData eventData)
    {
        // Don't call events if exceeded distance
        if (DistanceExceeded(eventData))
        {
            return;
        }

        OnPointerClickEvent?.Invoke(eventData);
    }
}
