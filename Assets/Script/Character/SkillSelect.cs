using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillSelect : MonoBehaviour
{
    public CharacterSO characterInActionSO;
    public VoidEventSO NextMotionEvent;

    public void SaveSkillSelect(int num)
    {
        characterInActionSO.character.skillSelect = num;
        BattleUIManager.Instance.choosingCharacter = null;
        NextMotionEvent.RaiseEvent();   
    }
}