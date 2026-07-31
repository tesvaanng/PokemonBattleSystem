using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class BaseEffectSO : ScriptableObject
{
    public string effectName;
    public Sprite effectTexture;

    public bool isPermanent;
    public int baseDuration;
    public int duration;

    public bool isStackable;
    public int stackCount;
    public int maxStack;

    public bool isExpired = false;
    public bool isDebuff;
    public virtual void InitializeEffect(string name, float multiplier, bool isPermanent, int duration, bool isStackable, int maxStack, bool isDebuff)
    {
        effectName = name;
        this.isPermanent = isPermanent;
        this.baseDuration = duration;
        this.duration = baseDuration;
        this.isStackable = isStackable;
        this.maxStack = maxStack;
        if (isStackable)
        {
            stackCount = 1;
        }
        this.isDebuff = isDebuff;
    }
    public abstract void OnApply(Character character);
    public abstract void OnRemove(Character character);
    public virtual void OnStack(Character character)
    {
        duration = baseDuration;
        if (isStackable && stackCount <= maxStack)
        {
            stackCount++;
        }
            
    }

    public virtual void OnStartGameRound(Character character) { }
    public virtual void OnStartCharacterRound(Character character) { }
    public virtual void OnBeforeUseSkill(Character character, Character enemy) { }
    public virtual void OnAfterUseSkill(Character character, Character enemy) { }
    public virtual void OnBeforeTakeDamage(Character character, Character enemy) { }
    public virtual float ChangeTakenDamage(Character character, Character enemy, float damage, DamageType damageType)
    {
        return damage;
    }
    public virtual void OnAfterTakeDamage(Character character, Character enemy, DamageType damageType) { }
    public virtual void OnEndCharacterRound(Character character)
    {//�غϜpһ
        if (!isPermanent)
        {
            duration -= 1;
            if (duration <= 0)
            {
                isExpired = true;
            }
        }
    }
    public virtual void OnEndGameRound(Character character) { }

    public virtual bool IsSameEffect(BaseEffectSO other)
    {
        return other.effectName == effectName;
    }
    public virtual bool IsStackable()
    {
        if (isStackable)
        {

            return true;
        }
        else
        {
            return false;
        }
    }
    public abstract string GetEffectText(Character character);
    public abstract string EndEffectText(Character character);

    public string GetDurationTimeInString()
    {
        return duration.ToString();
    }
    public  string GetStackCountInString()
    {
        int count = 0;
        if(stackCount>maxStack)
        {
            count = maxStack;
        }
        else
        {
            count = stackCount;
        }
        return count.ToString();
    }
    public bool IsDebuff()
    {
        return isDebuff;
    }
}
