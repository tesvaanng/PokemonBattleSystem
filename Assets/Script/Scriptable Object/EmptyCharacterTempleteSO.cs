using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Registry/EmptyCharacterTempleteSO")]
public class EmptyCharacterTempleteSO :ScriptableObject
{

    public string characterName;
    public int maxHp;
    public int speed;
    public int attack;
    public int defense;

    public BasePassiveSkillSO passiveSkill;
    public BaseActiveSkillSO activeSkill_1;
    public BaseActiveSkillSO activeSkill_2;

}
