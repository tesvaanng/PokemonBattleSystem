using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUIButton : MonoBehaviour
{
    bool isActive = false;
    public void ActiveClickEffect()
    {
        isActive = !isActive;
        GameObject gameObject = transform.GetChild(0).gameObject;
        gameObject.SetActive(isActive);
    }
}
