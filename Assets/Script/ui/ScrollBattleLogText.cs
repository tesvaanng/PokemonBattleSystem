using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.XR;
using UnityEngine;

public class ScrollBattleLogText : MonoBehaviour
{
    public GameObject textPrefab;
    public void AddLog(string text)
    {
        GameObject newLog = Instantiate(textPrefab, transform);
        newLog.GetComponent<TextMeshProUGUI>().text = text;
    }
    public void ClearText()
    {
        for(int i = transform.childCount - 1; i>=0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }
}
