using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(menuName = "Effect/BuffAndDebuff/DefenseBuff")]
public class DefenseBuffSO : BaseEffectSO
{
    public float defenseMultiplier;
    public float increaseValue;
    public float totalIncreaseValue;

    public override void InitializeEffect(string name, float multiplier, bool isPermanent, int duration, bool isStackable, int maxStack, bool isDebuff)
    {
        base.InitializeEffect(name, multiplier, isPermanent, duration, isStackable, maxStack, isDebuff);
        defenseMultiplier = multiplier - 1;
    }

    public override void OnApply(Character character)
    {
        increaseValue = character.baseDefense * defenseMultiplier;
        totalIncreaseValue += increaseValue;
        character.increaseDefenseValue += increaseValue;
        BattleUIManager.Instance.SetEventText(GetEffectText(character));
    }

    public override void OnRemove(Character character)
    {
        character.increaseDefenseValue -= totalIncreaseValue;
        BattleUIManager.Instance.SetEventText(EndEffectText(character));

    }

    public override void OnStack(Character character)
    {
        base.OnStack(character);
        if (stackCount <= maxStack)
        {
            increaseValue = character.baseDefense * defenseMultiplier;
            totalIncreaseValue += increaseValue;
            character.increaseDefenseValue += increaseValue;
            BattleUIManager.Instance.SetEventText(GetEffectText(character));
        }
    }
    public override string GetEffectText(Character character)
    {
        return character.characterName + "receive " + effectName + " buff for " + baseDuration + " round,  increase " + increaseValue + " defense, now have " + stackCount + " stack count";
    }

    public override string EndEffectText(Character character)
    {
        return character.characterName + "Lose " + effectName + " buff,  decease " + totalIncreaseValue + " defense.";
    }
}
