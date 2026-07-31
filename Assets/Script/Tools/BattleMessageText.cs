
using System.Collections;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class BattleMessageText
{
    public BattleMessageText() { }


    #region StrikeBack
    public string StrikeBackText(int id, string characterName, float damage)
    {
        string strikeBackText = "";
        switch (id)
        {
            case 0:
                strikeBackText = characterName + " passive active, strikeBack " + damage + " damage.";
                break;

            default:
                break;
        }
        return strikeBackText;
    }
    #endregion
    #region StrikeBackAttack
    public string StrikeBackAttackSuccess(float damage)
    {
        string text = "";
        text = " Skill successful, strikeBack " + damage + " damage.";
        return text;
    }
    public string StrikeBackAttackFail(string characterName)
    {
        string text = "";
        text = characterName + "do not get any damage before, skill was ineffective";
        return text;
    }
    #endregion
    #region NormalAttack
    public string NormalAttack(float damage)
    {
        string text = "";
        text = "Cause " + damage + " damage.";
        return text;
    }
    #endregion

    public string SkillFailedText(string characterName, string skillName, SkillFailType type)
    {
        if (type == SkillFailType.NotMeetCondition_HP)
        {
            return characterName + "HP condition was not met, skill failed.";
        }
        else
        {
            return characterName + " used " + skillName + ", but it failed.";
        }
    }
    public string UseSkillText(string characterName, string skillName, string tag)
    {
        string skillEffect = tag + ": " + characterName + " use " + skillName;
        return skillEffect;
    }
    public string HurtText(string characterName, float damage,string tag, DamageType damageType)
    {
        string hurtText = tag + ": " + characterName + " receive " + damage + " " + damageType + " damage.";
        return hurtText;
    }

    public string DeadText(string characterName, string tag)
    {
        string deadText = tag + ": " + characterName + " is dead.";
        return deadText;
    }
    public string LossHpText(string characterName, float damage, string tag, DamageType damageType)
    {
        string hurtText = tag + ": " + characterName + " Loss " + damage + " Hp";
        return hurtText;
    }
}
