using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Active/StrikeBackAttack")]
public class StrikeBackAttack : BaseActiveSkillSO
{
    
    public float strikeBackScaler;
    public override void UseSkill(Character character, Character target)
    {
        BattleMessageText text = new BattleMessageText();
        if (character.istakenDamage)
        {
            int damage = (int)Mathf.Max(character.receiveDamageValue * strikeBackScaler, 1);
            target.TakeDamage(character, damage, DamageType.StrikeBack);

            BattleUIManager.Instance.SetEventText(text.StrikeBackAttackSuccess(damage));
            character.istakenDamage = false;
        }
        else
        {
            BattleUIManager.Instance.SetEventText(text.StrikeBackAttackFail(character.characterName));
        }
        
    }

}
