using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseActiveSkillSO : ScriptableObject
{
    public string skillName;
    public abstract void UseSkill(Character attacker, Character target);
    public virtual void AfterUseSkill(Character attacker)
    {

    }
}
