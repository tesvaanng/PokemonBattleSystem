using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Effect/BuffAndDebuff/StunDebuff")]
public class StunDebuffSO : BaseEffectSO
{
    public override void InitializeEffect(string name, float multiplier, bool isPermanent, int duration, bool isStackable, int maxStack, bool isDebuff)
    {
        base.InitializeEffect(name, multiplier, isPermanent, duration, isStackable, maxStack, isDebuff);
    }
    public override void OnStartCharacterRound(Character character)
    {
        BattleUIManager.Instance.SetEventText(EffectActiveText(character));
        character.stopMove = true;

        character.RemoveEffect(this);
        //for (int i = character.Effects.Count - 1; i >= 0; i--)
        //{
        //    if(character.Effects[i].effectName == effectName)
        //    {
        //        EffectUIManager.Instance.OnEffectEnd(character, character.Effects[i]);
        //        character.Effects.RemoveAt(i);
        //    }
        //}
    }
    public string EffectActiveText(Character character)
    {
        return character.characterName + " have " + effectName + " Debuff, cannot use skill.";
    }
    public override string EndEffectText(Character character)
    {
        return character.characterName + " Lose " + effectName + " debuff, receive freedom";
    }

    public override string GetEffectText(Character character)
    {
        return character.characterName + " receive " + effectName + " debuff for " + baseDuration + " round, cannot use skill";
    }

    public override void OnApply(Character character)
    {
        BattleUIManager.Instance.SetEventText(GetEffectText(character));
    }

    public override void OnRemove(Character character)
    {
        BattleUIManager.Instance.SetEventText(EndEffectText(character));
    }
}
