using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SetupManager : Singleton<SetupManager>
{
    public CharacterListEventSO StartGameSettingEventSO;

    public bool finishSetup;
    [Header("Need Setup")]
    public bool finishSetBattleUI; 
    public bool finishSetBattleManager;
    public bool finishSetCharaterData;

    [Header("Need Pass")]
    public List<GameObject> passReceiverList;

    private int characterNum;
    private int finishSetCharacterNum;

    protected override void Awake()
    {
        base.Awake();
        StartGameSettingEventSO.OnEventRaise += SetCharacterNum;
    }

    private void SetCharacterNum(List<Character> list)
    {
        characterNum = list.Count;
    }

    private void Update()
    {
        if (!finishSetup&& IsFinishSetting())
        {
            finishSetup = true;
            foreach (GameObject passReceiver in passReceiverList)
            {
                passReceiver.GetComponent<IPass>().FinishSetup();
            }
        }
    }
    public void FinishSetCharacter()
    {
        finishSetCharacterNum++;
        if (finishSetCharacterNum >= characterNum)
        {
            finishSetCharaterData = true;
        }
    }
    public bool IsFinishSetting()
    {
        if (finishSetBattleUI && finishSetBattleManager && finishSetCharaterData)
        {
            return true;
        }
        return false;
    }

    public void ResetSetup()
    {
        finishSetup = false;
        finishSetBattleUI = false;
        finishSetBattleManager = false;
        finishSetCharaterData = false;
        characterNum = 0;
        finishSetCharacterNum = 0;
    }
}
