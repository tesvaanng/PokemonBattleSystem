using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class BattleManager : Singleton<BattleManager>, IPass
{
    [Header("Event Listen")]
    public CharacterListEventSO StartGameSettingEventSO;
    public VoidEventSO NextRoundEventSO;
    public CharacterEventSO ChracterDeadEventSO;


    public CharacterSO characterInActionSO;
    public CharacterSO targetCharacterSO;

    public List<Character> playerList;
    public List<Character> enemyList;
    public List<Character> totalCharacterList;
    public List<Character> selectSkillList;
    public List<Character> compareList;
    public List<Character> actionList;

    public List<Character> firstActionList;

    public bool newRound;
    //public bool isFinishSetup;
    public Action NextAction;

    public void FinishSetup()
    {
        NextRoundEventSO.RaiseEvent();
    }
    protected override void Awake()
    {
        base.Awake();
        playerList = new List<Character>();
        enemyList = new List<Character>();
        totalCharacterList = new List<Character>();
        selectSkillList = new List<Character>();
        compareList = new List<Character>();
        actionList = new List<Character>();
        firstActionList = new List<Character>();
        StartGameSettingEventSO.OnEventRaise += StsrtGameSetting;
        NextRoundEventSO.OnEventRaise += MoveNextMotion;
        ChracterDeadEventSO.OnEventRaise += CharacterDead;
    }
    public void MoveNextMotion()
    {
        //Debug.Log(NextAction.Method);
        NextAction?.Invoke();
    }


    private void ClearCharacterState()
    {
        foreach (Character item in totalCharacterList)
        {
            item.ClearState();
        }
    }
    public TextMeshProUGUI winText;
    private void CharacterDead(Character character)
    {
        totalCharacterList.Remove(character);
        actionList.Remove(character);
        compareList.Remove(character);
        selectSkillList.Remove(character);
        if (character.tag == "Player")
        {
            playerList.Remove(character);
        }
        else if (character.tag == "Enemy")
        {
            enemyList.Remove(character);
        }
        if (playerList.Count <= 0 || enemyList.Count <= 0)
        {
            winText.text = playerList.Count <= 0 ? "(Enemy)" + enemyList[0].characterName : "(Player)" + playerList[0].characterName;
            NextAction = EndFight;
        }
    }
    
    public void EndFight()
    {

        GameMenuUIManager.Instance.ActiveEndGameMenu(true);
    }
    public void ResetData()
    {
        playerList.Clear();
        enemyList.Clear();
        totalCharacterList.Clear();
        selectSkillList.Clear();
        compareList.Clear();
        actionList.Clear();
        firstActionList.Clear();
    }
    private void StsrtGameSetting(List<Character> character)
    {
        NextAction = NewRound;
        totalCharacterList.AddRange(character);
        foreach (Character item in character)
        {
            if (item.gameObject.CompareTag("Player"))
            {
                if (!playerList.Contains(item))
                {
                    playerList.Add(item);
                }
            }
            else if (item.gameObject.CompareTag("Enemy"))
            {
                if (!enemyList.Contains(item))
                {
                    enemyList.Add(item);
                }
            }
        }
        SetupManager.Instance.finishSetBattleManager = true;
    }
    public void NewRound()
    {
        NextAction = SelectAction;
        newRound = true;
        ClearCharacterState();

        for(int i = 0; i < totalCharacterList.Count; i++)
        {
            Character character = totalCharacterList[i];
            character.OnStartGameRound(character);
        }
        if (BattleUIManager.Instance.isHaveUnShownText())
        {
            BattleUIManager.Instance.ShowEventText(RoundState.StartRound);
        }
        else
        {
            NextRoundEventSO.RaiseEvent();
        }
        
    }
    public void SelectAction()
    {
        NextAction = AfterSkillSelect;
        if (newRound)
        {
            selectSkillList.Clear();
            newRound = false;
            selectSkillList.AddRange(totalCharacterList);
        }
        characterInActionSO.character = selectSkillList[0];
        BattleUIManager.Instance.ShowBattleUI(ActiveUI.Action, characterInActionSO.character);
    }
    public void AfterSkillSelect()
    {
        if (selectSkillList.Count <= 1)
        {
            NextAction = CompareCharacterSpeed;
            NextRoundEventSO.RaiseEvent();
        }
        else
        {
            selectSkillList.RemoveAt(0);
            NextAction = SelectAction;
            NextRoundEventSO.RaiseEvent();
        }
    }
    public void SetFirstActionNextRound(Character character)
    {
        Debug.Log("Set " + character.characterName + " first action next round");
        firstActionList.Add(character);
    }
    private void CompareCharacterSpeed()
    {
        int num = 0;
        NextAction = StartFight;

        compareList.Clear();
        actionList.Clear();

        compareList.AddRange(totalCharacterList);
        if(firstActionList.Count>0)
        {
            for (int i = firstActionList.Count -1;i>=0;i--)
            {
                //後手先手先行動
                Character targetChar = firstActionList[i];
                if (compareList.Contains(targetChar))
                {
                    actionList.Add(targetChar);
                    compareList.Remove(targetChar);
                    num++;
                    targetChar.actionOrder = num;
                }
            }
        }
        firstActionList.Clear();
        while (compareList.Count > 0)
        {
            Character fastest = compareList[0];
            foreach (Character item in compareList)
            {
                if (item.speed > fastest.speed)
                {
                    fastest = item;
                }
                if (item.speed == fastest.speed && UnityEngine.Random.value < 0.6)
                {
                    fastest = item;
                }
            }
            compareList.Remove(fastest);
            actionList.Add(fastest);
            num++;
            fastest.actionOrder = num;
        }
        NextRoundEventSO.RaiseEvent();
    }

    private void StartFight()
    {
        if (actionList.Count <= 0)
        {
            return;
        }
        NextAction = AfterStartFight;
        characterInActionSO.character = actionList[0];
        if (actionList[0].tag == "Player")
        {
            targetCharacterSO.character = enemyList[0];
        }
        else
        {
            targetCharacterSO.character = playerList[0];
        }
        actionList.RemoveAt(0);
        characterInActionSO.character.StartMotion();
    }
    public void AfterStartFight()
    {
        if (actionList.Count <= 0)
        {
            NextAction = EndRound;
            NextRoundEventSO.RaiseEvent();
        }
        else
        {
            NextAction = StartFight;
            NextRoundEventSO.RaiseEvent();
        }
    }
    public void EndRound()
    {
        NextAction = NewRound;
        for (int i = 0; i < totalCharacterList.Count; i++)
        {
            Character character = totalCharacterList[i];
            character.OnEndGameRound(character);
        }
        if (BattleUIManager.Instance.isHaveUnShownText())
        {
            BattleUIManager.Instance.ShowEventText(RoundState.EndRound);
        }
        else
        {
            NextRoundEventSO.RaiseEvent();
        }
    }
}