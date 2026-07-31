using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BasePassiveSkillSO : ScriptableObject
{
    public string skillName;
    public virtual void OnStartGameRound(Character character)
    {
        if(character.isDead) return;
    }
    public virtual void OnStartCharacterRound(Character character, Character enemy)
    {
        if (character.isDead) return;
    }
    public virtual void OnBeforeUseSkill(Character character, Character enemy)
    {
        if (character.isDead) return;
    }
    public virtual void OnAfterUseSkill(Character character, Character enemy)
    {
        if (character.isDead) return;
    }
    public virtual void OnBeforeTakeDamage(Character character, Character enemy)
    {
        if (character.isDead) return;
    }
    public virtual float ChangeTakenDamage(Character character, Character enemy,float damage, DamageType damageType)
    {
        return damage;
    }
    public virtual void OnAfterTakeDamage(Character character, Character enemy, DamageType damageType)
    {
        if (character.isDead) return;
    }
    public virtual void OnEndCharacterRound(Character character, Character enemy)
    {
        if (character.isDead) return;
    }
    public virtual void OnEndGameRound(Character character)
    {
        if (character.isDead) return;
    }
}
