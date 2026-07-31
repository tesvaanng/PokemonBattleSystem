using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName =("Skill/Passive/TestPassiveSkill"))]
public class TestPassiveSkill : BasePassiveSkillSO
{
    public BaseEffectSO template;
    public override void OnStartCharacterRound(Character character, Character enemy)
    {   
        base.OnStartCharacterRound(character, enemy);
        BattleUIManager.Instance.SetEventText(character.characterName + " passive skill active.");
        BaseEffectSO effect = Instantiate(template);
        effect.InitializeEffect("Stun Effect", 0, true, 1, false, 1, true);
        enemy.AddEffect(effect);
    }
}
