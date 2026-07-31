using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skill/Passive/DamageResistance")]
public class DamageResistance : BasePassiveSkillSO
{
    private float damageReduce;

    public float ResistantMultiplier;

    public override float ChangeTakenDamage(Character character, Character enemy, float incomeDamage, DamageType damageType)
    {
        
        float finalDamage;
        damageReduce = Mathf.Max(incomeDamage * ResistantMultiplier, 1);
        finalDamage = incomeDamage - damageReduce;
        BattleUIManager.Instance.SetEventText(PassiveSkillText((int)damageReduce, character));
        return finalDamage;
    }
    private string PassiveSkillText(int damage, Character character)
    {
        return character.characterName + " passive skill active, reduce " + damage + " damage. ";
    }
}
