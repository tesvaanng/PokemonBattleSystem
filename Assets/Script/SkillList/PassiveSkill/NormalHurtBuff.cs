using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Passive/NormalHurtBuff")]
public class NormalHurtBuff : BasePassiveSkillSO
{
    public AttackBuffSO attackBuffTemplate;
    public DefenseBuffSO defenceBuffTemplate;
    public override void OnAfterTakeDamage(Character character, Character enemy, DamageType damageType)
    {
        base.OnAfterTakeDamage(character, enemy, damageType);
        if (damageType == DamageType.None)
        {
            BattleUIManager.Instance.SetEventText(character.characterName + " receive normal attack, passive skill active." );
            AttackBuffSO attackBuff = Instantiate(attackBuffTemplate);
            attackBuff.InitializeEffect("Attack Increase", 1.03f, false, 5, true, 3, false);
            character.AddEffect(attackBuff);
            DefenseBuffSO defenceBuff = Instantiate(defenceBuffTemplate);
            defenceBuff.InitializeEffect("Defence Increase", 1.03f, false, 5, true, 3, false);
            character.AddEffect(defenceBuff);
        }
    }
}
