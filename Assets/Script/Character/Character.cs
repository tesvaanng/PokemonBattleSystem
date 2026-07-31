using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static UnityEngine.EventSystems.EventTrigger;

public class Character : MonoBehaviour
{
    public int actionOrder;
    public bool AutoSkill;
    [Header("eventListen")]
    public CharacterEventSO ChracterDeadEventSO;
    public VoidEventSO NextCharacterEvent;
    public VoidEventSO NextRoundEvent;

    public CharacterSO targetCharacterSO;

    [Header("Skill")]
    public BasePassiveSkillSO PassiveSkill;
    public BaseActiveSkillSO ActiveSkill1;
    public BaseActiveSkillSO ActiveSkill2;

    [Header("Effect")]
    [SerializeReference] public List<BaseEffectSO> Effects = new List<BaseEffectSO>();

    [Header("base setting")]
    public string characterName;
    public float maxHp;
    public float speed;
    public int baseAttack;
    public int baseDefense;

    [Header("stateValue")]
    public float currentHp;
    public float CurrentAttack => baseAttack + increaseAttackValue;
    public float CurrentDefense => baseDefense + increaseDefenseValue;
    public float shieldValue;

    public float increaseHpValue;
    public float increaseAttackValue;
    public float increaseDefenseValue;

    public int skillSelect;
    public float receiveDamageValue;
    public float takeDamageValue;
    public bool istakenDamage;
    public bool isDead;
    public bool stopMove;

    public Action NextAction;
    #region Getter
    public BasePassiveSkillSO GetPassiveSkill()
    {
        return PassiveSkill;
    }
    public BaseActiveSkillSO GetActiveSkill1()
    {
        return ActiveSkill1;
    }
    public BaseActiveSkillSO GetActiveSkill2()
    {
        return ActiveSkill2;
    }
    #endregion
    
    public void InitilizeCharacterData(EmptyCharacterTempleteSO templeteSO)
    {
        if (templeteSO == null)
        {
            return;
        }
        
        characterName = templeteSO.characterName;
        maxHp = templeteSO.maxHp;
        speed = templeteSO.speed;
        baseAttack = templeteSO.attack;
        baseDefense = templeteSO.defense;

        PassiveSkill = Instantiate(templeteSO.passiveSkill);
        ActiveSkill1 = Instantiate(templeteSO.activeSkill_1);
        ActiveSkill2 = Instantiate(templeteSO.activeSkill_2);

        currentHp = maxHp;
        SetupManager.Instance.FinishSetCharacter();
    }
    public void StartMotion()
    {
        if (isDead)
        {
            return;
        }

        OnStartCharacterRound(this, targetCharacterSO.character);


        if (!stopMove)
        {
            NextCharacterEvent.OnEventRaise += UsingSkill;
        }
        else
        {
            NextCharacterEvent.OnEventRaise += EndMotion;
        }

        if (BattleUIManager.Instance.isHaveUnShownText())
        {
            BattleUIManager.Instance.ShowEventText(RoundState.StartingMotion);
        }
        else
        {
            NextCharacterEvent.RaiseEvent();
        }
    }
    public void UsingSkill()
    {
        NextCharacterEvent.OnEventRaise -= UsingSkill;
        if (isDead)
        {
            return;
        }
        OnBeforeUseSkill(this, targetCharacterSO.character);
        UseSkill();
        OnAfterUseSkill(this, targetCharacterSO.character);
        
        NextCharacterEvent.OnEventRaise += EndMotion;

        if (BattleUIManager.Instance.isHaveUnShownText())
        {
            BattleUIManager.Instance.ShowEventText(RoundState.duringMotion);
        }
        else
        {
            NextCharacterEvent.RaiseEvent();
        }
    }
    public void EndMotion()
    {
        NextCharacterEvent.OnEventRaise -= EndMotion;
        if (isDead)
        {
            return;
        }
        //減效果回合一定在被動前


        OnEndCharacterRound(this, targetCharacterSO.character);
        if (BattleUIManager.Instance.isHaveUnShownText())
        {
            BattleUIManager.Instance.ShowEventText(RoundState.EndingMotion);
        }
        else
        {
            NextRoundEvent.RaiseEvent();
        }
    }
    public void UseSkill()
    {
        if (isDead)
        {
            return;
        }

        BattleMessageText text = new BattleMessageText();
        switch (skillSelect)
        {
            case 0:

                break;
            case 1:

                BattleUIManager.Instance.SetEventText(text.UseSkillText(characterName, ActiveSkill1.skillName, gameObject.tag));
                ActiveSkill1.UseSkill(this, targetCharacterSO.character);
                ActiveSkill1.AfterUseSkill(this);
                break;
            case 2:
                BattleUIManager.Instance.SetEventText(text.UseSkillText(characterName, ActiveSkill2.skillName, gameObject.tag));
                ActiveSkill2.UseSkill(this, targetCharacterSO.character);
                ActiveSkill2.AfterUseSkill(this);
                break;
        }
    }
    
    public void Heal(float value)
    {
        currentHp = Mathf.Min(currentHp + value, maxHp);
        Debug.Log("heal");
        BattleUIManager.Instance.SetStateUI(this, true);
    }

    public float TakeDamage(Character attacker, float damage, DamageType damageType, bool isHasLostText = false)
    {
        BattleMessageText text = new BattleMessageText();

        if (damageType == DamageType.Lost)
        {
            currentHp = Mathf.Max(currentHp - damage, 0);
            BattleUIManager.Instance.SetStateUI(this, false);
            if (currentHp > 0)
            {
                if (!isHasLostText)
                {
                    BattleUIManager.Instance.SetEventText(text.LossHpText(characterName, takeDamageValue, gameObject.tag, damageType));
                }
            }
            else
            {
                if (!isHasLostText)
                {
                    BattleUIManager.Instance.SetEventText(text.LossHpText(characterName, takeDamageValue, gameObject.tag, damageType));
                }
                BattleUIManager.Instance.SetEventText(text.DeadText(characterName, gameObject.tag));
                ChracterDeadEventSO.RaiseEvent(this);
                isDead = true;
            }
            return -1;
        }
        receiveDamageValue = damage;

        takeDamageValue = DamageAfterCalaulate(this, targetCharacterSO.character, damage, damageType);

        OnBeforeTakeDamage(this, targetCharacterSO.character);

        takeDamageValue = Mathf.Max(takeDamageValue, 0);
        currentHp = Mathf.Max(currentHp - takeDamageValue, 0);
        istakenDamage = true;
        BattleUIManager.Instance.SetStateUI(this, false);

        BattleUIManager.Instance.SetEventText(text.HurtText(characterName, takeDamageValue, gameObject.tag, damageType));
        if (currentHp <= 0)
        {
            BattleUIManager.Instance.SetEventText(text.DeadText(characterName, gameObject.tag));
            ChracterDeadEventSO.RaiseEvent(this);
            isDead = true;
        }
        OnAfterTakeDamage(this, attacker, damageType);
        return takeDamageValue;
    }
    #region effectSystem
    public void AddEffect(BaseEffectSO newEffect)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            var effect = Effects[i];
            if (effect.IsSameEffect(newEffect))
            {
                if (effect.IsStackable())
                {
                    effect.OnStack(this);
                    EffectUIManager.Instance.OnStackEffect(this, newEffect);
                    return;
                }
                else
                {
                    //remove old effect
                    effect.OnRemove(this);
                    Effects.RemoveAt(i);

                    Effects.Add(newEffect);
                    newEffect.OnApply(this);
                    return;
                }
            }
        }
        Effects.Add(newEffect);
        newEffect.OnApply(this);
        EffectUIManager.Instance.OnAddEffectIcon(this, newEffect);
    }
    public void RemoveEffect(BaseEffectSO targetEffect)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            if (Effects[i].effectName == targetEffect.effectName)
            {
                EffectUIManager.Instance.OnEffectEnd(this, Effects[i]);
                Effects.RemoveAt(i);
            }
        }
    }
    public BaseEffectSO GetAndCheckEffect(BaseEffectSO targetEffect)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            if (Effects[i].effectName == targetEffect.effectName)
            {
                return Effects[i];
            }
        }
        return null;
    }
    #endregion

    #region stateSystem
    public virtual void OnStartGameRound(Character character)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            Effects[i].OnStartGameRound(character);
        }
        PassiveSkill.OnStartGameRound(character);
    }
    public void OnStartCharacterRound(Character character, Character enemy)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            Effects[i].OnStartCharacterRound(character);
        }
        PassiveSkill.OnStartCharacterRound(character, enemy);
    }
    public void OnBeforeUseSkill(Character character, Character enemy)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            Effects[i].OnBeforeUseSkill(character, enemy);
        }
        PassiveSkill.OnBeforeUseSkill(character, enemy);
    }
    public void OnAfterUseSkill(Character character, Character enemy)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            Effects[i].OnAfterUseSkill(character, enemy);
        }
        PassiveSkill.OnAfterUseSkill(character, enemy);
    }
    public void OnBeforeTakeDamage(Character character, Character enemy)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            Effects[i].OnBeforeTakeDamage(character, enemy);
        }
        PassiveSkill.OnBeforeTakeDamage(character, enemy);
    }
    public float DamageAfterCalaulate(Character character, Character enemy, float damage, DamageType damageType)
    {//passive->effect->Defense
        float changeDamage = damage;

        changeDamage = PassiveSkill.ChangeTakenDamage(character, targetCharacterSO.character, changeDamage, damageType);

        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            changeDamage = Effects[i].ChangeTakenDamage(character, enemy, changeDamage, damageType);
        }

        switch (damageType)
        {
            case DamageType.Real:
                break;
            case DamageType.StrikeBack:
                if (shieldValue > 0)
                {
                    changeDamage = Mathf.Max(changeDamage - shieldValue, 0);
                    if (changeDamage < shieldValue)
                    {
                        BattleUIManager.Instance.SetEventText("shield have reduce " + changeDamage + " damage");
                        shieldValue -= changeDamage;
                    }
                    else
                    {
                        BattleUIManager.Instance.SetEventText("shield have reduce " + shieldValue + " damage");
                        shieldValue = 0;
                    }
                }
                break;
            default:
                if (shieldValue > 0)
                {
                    changeDamage = Mathf.Max(changeDamage - shieldValue, 0);
                    if (changeDamage < shieldValue)
                    {
                        BattleUIManager.Instance.SetEventText("shield have reduce " + changeDamage + " damage");
                        shieldValue -= changeDamage;
                    }
                    else
                    {
                        BattleUIManager.Instance.SetEventText("shield have reduce " + shieldValue + " damage");
                        shieldValue = 0;
                    }
                }
                changeDamage = Mathf.Max(changeDamage - CurrentDefense, 0);
                break;
        }
        return changeDamage;
    }
    public void OnAfterTakeDamage(Character character, Character enemy, DamageType damageType)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            Effects[i].OnAfterTakeDamage(character, enemy, damageType);
        }
        PassiveSkill.OnAfterTakeDamage(character, enemy, damageType);
    }
    public void OnEndCharacterRound(Character character, Character enemy)
    {
        //減效果回合一定在被動前
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            var effect = Effects[i];
            effect.OnEndCharacterRound(character);

            if (effect.isExpired)
            {
                effect.OnRemove(character);



                Effects.RemoveAt(i);
                EffectUIManager.Instance.OnEffectEnd(character, effect);
            }
            else
            {
                EffectUIManager.Instance.OnAfterRound(character, effect);
            }
        }

        PassiveSkill.OnEndCharacterRound(character, enemy);
    }
    public void OnEndGameRound(Character character)
    {
        for (int i = Effects.Count - 1; i >= 0; i--)
        {
            var effect = Effects[i];
            effect.OnEndGameRound(character);
        }
        PassiveSkill.OnEndGameRound(character);
    }
    #endregion



    public void ClearState()
    {
        skillSelect = 0;
        istakenDamage = false;
        stopMove = false;
    }
}