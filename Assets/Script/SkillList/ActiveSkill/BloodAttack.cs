using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Active/BloodAttack")]
public class BloodAttack : BaseActiveSkillSO
{
    private float value;
    public float damageMultiplier;
    public CharacterEventSO CharacterDeadEventSO;
    public Character character;
    public override void UseSkill(Character attacker, Character target)
    {
        
        character = attacker;
        if(attacker.GetPassiveSkill() is BloodBurn bloodBurn)
        {
            CharacterDeadEventSO.OnEventRaise += KilledEnemy;
            value = bloodBurn.bloodBurnAmount * damageMultiplier;
            bloodBurn.bloodBurnAmount = 0;
            target.TakeDamage(attacker, value, DamageType.Real);
        }
    }
    public override void AfterUseSkill(Character attacker)
    {
        CharacterDeadEventSO.OnEventRaise -= KilledEnemy;
    }
    public void KilledEnemy(Character deadCharacter)
    {
        if (deadCharacter.actionOrder != character.actionOrder)
        {
            float healValue = character.maxHp * 0.7f;
            character.Heal(healValue);
        }
    }
}
