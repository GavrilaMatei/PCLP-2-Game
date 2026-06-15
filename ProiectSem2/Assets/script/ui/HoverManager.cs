using System;
using TMPro;
using UnityEngine;

public class HoverManager : MonoBehaviour
{
    public TextMeshProUGUI tipText;
    public RectTransform TipWindow;

    public static Action <string, Vector2> onmousehover;
    public static Action onmouseoff;
    void Start()
    {
        hidetip();
    }
    private void OnEnable()
    {
        onmousehover += showtip;
        onmouseoff += hidetip;
    }
    private void OnDisable()
    {
        onmousehover -= showtip;
        onmouseoff -= hidetip;
    }

    private void showtip(string tip, Vector2 mousepos)
    {
        tipText.text = tip;
        TipWindow.sizeDelta = new Vector2(tipText.preferredWidth > 300 ? 300 :tipText.preferredWidth,tipText.preferredHeight);

        TipWindow.gameObject.SetActive(true);
        TipWindow.transform.position = new Vector2(mousepos.x + TipWindow.sizeDelta.x / 2 + 35, mousepos.y);
    }
    private void hidetip()
    {
        tipText.text = default;
        TipWindow.gameObject.SetActive(false);
    }

}
