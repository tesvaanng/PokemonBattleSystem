using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Active/NormalAttack")]
public class NormalAttack : BaseActiveSkillSO
{
    public override void UseSkill(Character attacker, Character target)
    {
        target.TakeDamage(attacker, attacker.CurrentAttack, DamageType.None);

        BattleMessageText text = new BattleMessageText();
        BattleUIManager.Instance.SetEventText(text.NormalAttack(attacker.CurrentAttack));
    }
}
