using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(menuName = "Effect/BuffAndDebuff/AttackBuff")]
public class AttackBuffSO : BaseEffectSO
{
    public float attackMultiplier;
    public float increaseValue;
    public float totalIncreaseValue;
    
    public override void InitializeEffect(string name, float multiplier, bool isPermanent, int duration, bool isStackable, int maxStack, bool isDebuff)
    {
        base.InitializeEffect(name, multiplier, isPermanent, duration, isStackable, maxStack, isDebuff);
        attackMultiplier = multiplier - 1;
    }

    public override void OnApply(Character character)
    {
        increaseValue = character.baseAttack * attackMultiplier;
        totalIncreaseValue += increaseValue;
        character.increaseAttackValue += increaseValue;
        BattleUIManager.Instance.SetEventText(GetEffectText(character));
    }

    public override void OnRemove(Character character)
    {
        character.increaseAttackValue -= totalIncreaseValue;
        BattleUIManager.Instance.SetEventText(EndEffectText(character));
        
    }

    public override void OnStack(Character character)
    {
        base.OnStack(character);
        if (stackCount <= maxStack)
        {
            increaseValue = character.baseAttack * attackMultiplier;
            totalIncreaseValue += increaseValue;
            character.increaseAttackValue += increaseValue;
            BattleUIManager.Instance.SetEventText(GetEffectText(character));
        }
    }
    public override string GetEffectText(Character character)
    {
        return character.characterName + "receive " + effectName + " buff for " + baseDuration + " round,  increase " + increaseValue + " attack, now have " + stackCount + " stack count";
    }

    public override string EndEffectText(Character character)
    {
        return character.characterName + "Lose " + effectName + " buff,  decease " + totalIncreaseValue + " attack.";
    }
}
