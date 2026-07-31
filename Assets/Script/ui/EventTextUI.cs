using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventTextUI : MonoBehaviour
{
    public VoidEventSO NextRoundEvent;
    public VoidEventSO NextCharacterEvent;
    public List<string> showTextList;

    public TextMeshProUGUI eventText;

    public RoundState roundState;
    public void AddShowTextEvent(string text)
    {
        showTextList.Add(text);
    }

    public ScrollBattleLogText scrollBattleLog;
    public bool ShowText(RoundState state)
    {
        
        roundState = state;
        
        if (showTextList.Count > 0)
        {
            eventText.text = showTextList[0];
            scrollBattleLog.AddLog(eventText.text);
            showTextList.RemoveAt(0);
            return true;
        }
        else if (roundState == RoundState.StartingMotion || roundState == RoundState.duringMotion)
        {
            NextCharacterEvent.RaiseEvent();
            return false;
        }
        else
        {
            Debug.Log("1");
            NextRoundEvent.RaiseEvent();
            return false;
        }
    }
    public void ShowNextText()
    {//button on click event
        if (showTextList.Count > 0)
        {
            eventText.text = showTextList[0];
            scrollBattleLog.AddLog(eventText.text);
            showTextList.RemoveAt(0);
        }
        else if (roundState == RoundState.StartingMotion || roundState == RoundState.duringMotion)
        {
            NextCharacterEvent.RaiseEvent();
        }
        else
        {
            NextRoundEvent.RaiseEvent();
        }
    }
    public bool isHaveUnShownText()
    {
        if (showTextList.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}