using System;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Passive/SkillStunOrShield")]
public class SkillStunOrShield : BasePassiveSkillSO
{
    public StunDebuffSO stunDebuffTemplate;
    [Range(0f,1f)]public float stunChance;
    [Range(0f, 1f)] public float shieldPercent;
    public override void OnAfterUseSkill(Character character, Character enemy)
    {
        if (character.actionOrder < enemy.actionOrder)
        {
            float randomValue = UnityEngine.Random.value;
            if(randomValue <= stunChance)
            {
                StunDebuffSO effect = Instantiate(stunDebuffTemplate);
                effect.InitializeEffect("Stun Effect", 0, true, 1, false, 1, true);
                enemy.AddEffect(effect);
                BattleUIManager.Instance.SetEventText(character.characterName + " passive skill active, Stun enemy.");
            }
            
        }
        else
        {
            float value = character.currentHp * shieldPercent;
            character.shieldValue += value;
            BattleUIManager.Instance.SetEventText(character.characterName + " passive skill active, gain " + value + " shield.");
        }
    }
}
