using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Passive/BloodBurn")]
public class BloodBurn : BasePassiveSkillSO
{
    public float bloodBurnMultiplier = 0.8f;
    public float bloodBurnAmount;
    public override void OnStartGameRound(Character character)
    {
        base.OnStartGameRound(character);
        bloodBurnAmount += character.currentHp * bloodBurnMultiplier;
        //character.currentHp -= character.currentHp* bloodBurnMultiplier;
        //BattleUIManager.Instance.SetStateUI(character);
        character.TakeDamage(character, character.currentHp * bloodBurnMultiplier,DamageType.Lost,true);
        BattleUIManager.Instance.SetEventText(PassiveSkillText(character));
    }
    private string PassiveSkillText(Character character)
    {
        return character.characterName + " burn " + bloodBurnAmount + " hp, gain " + bloodBurnAmount + " blood point.";
    }
}
