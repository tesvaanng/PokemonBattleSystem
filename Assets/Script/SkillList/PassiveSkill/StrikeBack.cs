using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Passive/SkrikeBack")]
public class StrikeBack : BasePassiveSkillSO
{
    public float damageMultiplier;
    public override void OnAfterTakeDamage(Character character, Character enemy, DamageType damageType)
    {
        if(damageType == DamageType.StrikeBack)
        {
            return;
        }
        base.OnAfterTakeDamage(character, enemy, damageType);
        float damage = character.takeDamageValue * damageMultiplier;

        BattleMessageText text = new BattleMessageText();
        BattleUIManager.Instance.SetEventText(text.StrikeBackText(0,character.characterName,damage));
        enemy.TakeDamage(character, damage, DamageType.StrikeBack);
    }
}
