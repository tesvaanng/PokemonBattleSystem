using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Active/StoreDamageAndStrikeBack")]
public class StoreDamageAndStrikeBack : BaseActiveSkillSO
{
    public string effectName;
    public ChargingEffectSO template;
    public float storedDamage;
    public float multiplier;
    public override void UseSkill(Character attacker, Character target)
    {
        ChargingEffectSO effect = Instantiate(template);
        effect.InitializeEffect(effectName, 1, true, 1, false, 1, false);
        //TODO:ask when attack
        if (!attacker.GetAndCheckEffect(effect))
        {
            attacker.AddEffect(effect);
        }
        else
        {
            if(attacker.GetAndCheckEffect(effect) is ChargingEffectSO chargeEffect)
            {
                attacker.AutoSkill = false;
                float damage = (attacker.CurrentAttack + chargeEffect.chargeValue) * multiplier;
                target.TakeDamage(attacker, damage,DamageType.Normal);
                attacker.RemoveEffect(effect);
            }
        }
        
    }
}   
