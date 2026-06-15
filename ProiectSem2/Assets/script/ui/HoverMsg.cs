using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverMsg : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public string TipToShow;
    public void OnPointerEnter(PointerEventData eventData)
    {
        StopAllCoroutines();
        showTip();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopAllCoroutines();
        HoverManager.onmouseoff();
    }

    private void showTip()
    {
        HoverManager.onmousehover(TipToShow, Input.mousePosition);
    }
}
