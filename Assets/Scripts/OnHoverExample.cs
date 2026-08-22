using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnHoverExample : MonoBehaviour
{
    public GameObject extraDisplayInfo;
    public void HoverEnterExample()
    {
        extraDisplayInfo.transform.localPosition = extraDisplayInfo.transform.localPosition + new Vector3(0, -500, 0);
        Debug.Log("Mouse Over");
    }

    public void HoverExitExample()
    {
        extraDisplayInfo.transform.localPosition = extraDisplayInfo.transform.localPosition + new Vector3(0, 500, 0);
        Debug.Log("Mouse Out");
    }
}
