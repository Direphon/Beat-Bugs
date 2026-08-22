using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class MenuHovering : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private bool isHovering = false;

    public static MenuHovering main;
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        UIManager.main.SetHoveringState(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        UIManager.main.SetHoveringState(false);
    }
    public void SetHovering()
    {
        isHovering = true;
        UIManager.main.SetHoveringState(true);
    }
}
