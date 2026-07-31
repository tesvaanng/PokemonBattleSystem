using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Active/AttackAndBuffAndHeal")]
public class AttackAndBuffAndHeal : BaseActiveSkillSO
{
    public float increaseAttackPercent;
    public float healPercent;
    public override void UseSkill(Character attacker, Character target)
    {
        float attackDamage = attacker.CurrentAttack + attacker.CurrentAttack * increaseAttackPercent;
        float healValue = target.TakeDamage(attacker, attackDamage, DamageType.Normal) * healPercent;
        attacker.Heal(healValue);
    }
}
