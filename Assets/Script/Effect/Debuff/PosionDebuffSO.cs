using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Effect/BuffAndDebuff/BuffAndDebuffPosionDebuff")]
public class PosionDebuffSO : BaseEffectSO
{
    public float loseHealthValue;
    public override void InitializeEffect(string name, float damage, bool isPermanent, int duration, bool isStackable, int maxStack, bool isDebuff)
    {
        base.InitializeEffect(name, damage, isPermanent, duration, isStackable, maxStack, isDebuff);
        loseHealthValue = damage;
    }

    public override string EndEffectText(Character character)
    {
        return character.characterName + "lose " + effectName + " debuff";
    }

    public override string GetEffectText(Character character)
    {
        return character.characterName + "receive " + effectName + " debuff for " + baseDuration + " round, lose " + loseHealthValue + " hp every round, now have " + stackCount + " stack count";
    }

    public override void OnApply(Character character)
    {
        //show image
    }

    public override void OnRemove(Character character)
    {
        BattleUIManager.Instance.SetEventText(EndEffectText(character));
    }
    public override void OnStartCharacterRound(Character character)
    {
        BattleUIManager.Instance.SetEventText(effectName + " active");
        character.TakeDamage(character,loseHealthValue*stackCount,DamageType.Real);
    }
}
