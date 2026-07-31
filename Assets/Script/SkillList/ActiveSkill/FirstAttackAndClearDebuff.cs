using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Active/FirstAttackAndCleatDebuff")]
public class FirstAttackAndClearDebuff : BaseActiveSkillSO
{
    float hpLimitPercent = 0.4f;
    float healPercent = 0.15f;
    float attackMultiplier = 1.28f;

    public string effectName;
    public ChargingEffectSO template;

    public override void UseSkill(Character attacker, Character target)
    {
        if (attacker.currentHp > attacker.maxHp * hpLimitPercent)
        {
            BattleMessageText text = new BattleMessageText();
            BattleUIManager.Instance.SetEventText(text.SkillFailedText(attacker.characterName, skillName,SkillFailType.NotMeetCondition_HP));
            return;
        }

        float healValue = attacker.maxHp * healPercent;
        attacker.Heal(healValue);
        for (int i = attacker.Effects.Count - 1; i >= 0; i--)
        {
            if (attacker.Effects[i].IsDebuff())
            {
                attacker.RemoveEffect(attacker.Effects[i]);
            }   
        }

        ChargingEffectSO effect = Instantiate(template);
        effect.InitializeEffect(effectName, 1, true, 1, false, 1, false);
        if (!attacker.GetAndCheckEffect(effect))
        {
            attacker.AddEffect(effect);
            BattleManager.Instance.SetFirstActionNextRound(attacker);
        }
        else
        {
            if(attacker.GetAndCheckEffect(effect) is ChargingEffectSO chargeEffect)
            {
                attacker.AutoSkill = false;
                float damage = attacker.CurrentAttack * attackMultiplier;
                target.TakeDamage(attacker, damage,DamageType.Normal);
                attacker.RemoveEffect(effect);
            }
        }
    }
    
}
