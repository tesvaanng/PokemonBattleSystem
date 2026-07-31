using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class BattleUIManager : Singleton<BattleUIManager>
{
    [Header("Call Event")]
    public VoidEventSO NextRoundEvent;

    public GameObject playerState;
    public GameObject enemyState;

    public EventTextUI eventTextUI;
    public GameObject battleUI;
    private GameObject actionUI;
    private GameObject skillUI;
    private GameObject eventUI;
    //private TextMeshProUGUI eventText;

    public Character choosingCharacter;

    [Header("Event Listen")]
    public CharacterListEventSO StartGameSettingEventSO;
    protected override void Awake()
    {
        base.Awake();
        actionUI = battleUI.transform.Find("Action UI").gameObject;
        skillUI = battleUI.transform.Find("Skill UI").gameObject;
        eventUI = battleUI.transform.Find("Event UI").gameObject;
        //eventText = eventUI.transform.Find("Text").GetComponent<TextMeshProUGUI>();
    }
    private void OnEnable()
    {
        StartGameSettingEventSO.OnEventRaise += SetStateUI;
    }
    private void OnDisable()
    {
        StartGameSettingEventSO.OnEventRaise -= SetStateUI;
    }

    private void SetStateUI(List<Character> character)
    {//start game
        foreach (Character item in character)
        {
            if (item.gameObject.CompareTag("Player"))
            {
                playerState.GetComponent<CharacterStateBar>().ResetCharacterBar(item);
            }
            else if (item.gameObject.CompareTag("Enemy"))
            {
                enemyState.GetComponent<CharacterStateBar>().ResetCharacterBar(item);
            }
        }
        SetupManager.Instance.finishSetBattleUI = true;
    }
    public void SetStateUI(Character character, bool isHeal)
    {
        if (character.gameObject.CompareTag("Player"))
        {
            playerState.GetComponent<CharacterStateBar>().SetCharacterStateBar(character,isHeal);
        }
        else if (character.gameObject.CompareTag("Enemy"))
        {
            enemyState.GetComponent<CharacterStateBar>().SetCharacterStateBar(character,isHeal);
        }
    }

    public void ShowBattleUI(ActiveUI activeUI, Character character = null)
    {
        if (character != null)
        {//show skill name
            choosingCharacter = character;
            Transform skillTextTrans = skillUI.transform.GetChild(0);
            skillTextTrans.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = character.GetActiveSkill1().skillName;
            skillTextTrans.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = character.GetActiveSkill2().skillName;
        }
        skillUI.SetActive(activeUI == ActiveUI.Skill);
        eventUI.SetActive(activeUI == ActiveUI.Event);
        actionUI.SetActive(activeUI == ActiveUI.Action);
    }
    
    public void ShowBattleUI(int num)
    {//button on click event
        switch (num)
        {
            case 1: 
                //TODO:skip select skill
                if(choosingCharacter.AutoSkill)
                {
                    NextRoundEvent.RaiseEvent();
                    break;
                }
                ShowBattleUI(ActiveUI.Skill);
                break;
            case 2:
                ShowBattleUI(ActiveUI.Event);
                break;
            case 3:
                ShowBattleUI(ActiveUI.Action);
                break;
        }
    }
    public void SetEventText(string text)
    {
        eventTextUI.AddShowTextEvent(text);
    }
    public void ShowEventText(RoundState state)
    {
        ShowBattleUI(ActiveUI.Event);
        eventTextUI.ShowText(state);
    }
    public bool isHaveUnShownText()
    {
        return eventTextUI.isHaveUnShownText();
    }
}