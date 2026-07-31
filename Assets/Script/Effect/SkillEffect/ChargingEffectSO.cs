using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Effect/SkillEffect/ChargingEffectSO")]
public class ChargingEffectSO : BaseEffectSO
{
    public int autoSkillNum;
    public int chargingRound = 0;
    public float chargeValue = 0;
    public override void InitializeEffect(string name, float skillNum, bool isPermanent, int chargingRound, bool isStackable, int maxStack, bool isDebuff)
    {
        base.InitializeEffect(name, skillNum, isPermanent, chargingRound, isStackable, maxStack, isDebuff);
        autoSkillNum = (int)skillNum;
    }
    public override void OnStartGameRound(Character character)
    {
        base.OnStartGameRound(character);
        if(chargingRound>=duration)
        {
            character.skillSelect = autoSkillNum;
            
            character.AutoSkill = true;
        }
    }
    public override void OnEndGameRound(Character character)
    {
        base.OnEndGameRound(character);
        chargingRound++;
    }
    public override void OnAfterTakeDamage(Character character, Character enemy, DamageType damageType)
    {
        base.OnAfterTakeDamage(character, enemy, damageType);
        chargeValue += character.takeDamageValue;
    }

    public string EffectActiveText(Character character)
    {
        return null;
    }
    public override string EndEffectText(Character character)
    {
        return character.characterName + " end charge.";
    }

    public override string GetEffectText(Character character)
    {
        return character.characterName + " is start charging.";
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
