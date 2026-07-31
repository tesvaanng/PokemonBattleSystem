using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectUIManager : Singleton<EffectUIManager>
{
    public GameObject playerEffectIconContainer;
    public GameObject enemyEffectIconContainer;
    public GameObject IconPrefeb;

    Dictionary<Character, List<EffectIconUI>> CharacterBuffDict;
    protected override void Awake()
    {
        base.Awake();
        CharacterBuffDict = new Dictionary<Character, List<EffectIconUI>>();
    }
    public void OnAddEffectIcon(Character character,BaseEffectSO effect)
    {
        Transform container = GetContainer(character);
        if (container == null)
        {
            return;
        }

        GameObject buffObj = Instantiate(IconPrefeb, container);
        EffectIconUI buffIcon = buffObj.GetComponent<EffectIconUI>();
        buffIcon.InitializeIcon(effect);

        if (!CharacterBuffDict.ContainsKey(character))
        {
            CharacterBuffDict[character] = new List<EffectIconUI>();
        }
        CharacterBuffDict[character].Add(buffIcon);

    }
    public void OnStackEffect(Character character, BaseEffectSO effect)
    {
        if (!CharacterBuffDict.ContainsKey(character))
        {
            return;
        }

        foreach (var item in CharacterBuffDict[character])
        {
            if(item.IsSameEffect(effect))
            {
                item.UpdateBuffIcon();
            }
        }
    }
    public void OnEffectEnd(Character character, BaseEffectSO effect)
    {
        if (!CharacterBuffDict.ContainsKey(character))
        {
            return;
        }
        
        for(int i = CharacterBuffDict[character].Count -1; i>=0; i--)
        {
            EffectIconUI targetIcon;
            if (CharacterBuffDict[character][i].IsSameEffect(effect))
            {
                targetIcon = CharacterBuffDict[character][i];
                CharacterBuffDict[character].Remove(targetIcon);
                Destroy(targetIcon.gameObject);
                break;
            }
        }
    }
    public void OnAfterRound(Character character, BaseEffectSO effect)
    {
        if (!CharacterBuffDict.ContainsKey(character))
        {
            return;
        }

        foreach (var item in CharacterBuffDict[character])
        {
            if (item.IsSameEffect(effect))
            {
                item.UpdateBuffIcon();
            }
        }
    }
    public Transform GetContainer(Character character)
    {
        if(character.gameObject.tag == "Player")
        {
            return playerEffectIconContainer.transform;
        }
        if(character.gameObject.tag == "Enemy")
        {
            return enemyEffectIconContainer.transform;
        }
        return null;
    }
}
