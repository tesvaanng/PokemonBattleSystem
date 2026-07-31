using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Registry/CharacterRegistryList")]
public class CharacterRegistryList : ScriptableObject
{
    public List<EmptyCharacterTempleteSO> characterList;

    public EmptyCharacterTempleteSO GetTepleteByName(string name)
    {
        foreach(EmptyCharacterTempleteSO item in characterList)
        {
            if(item.characterName == name)
            {
                return item;
            }
        }
        return null;
    }

    public List<string> GetCharacterNameList()
    {
        List<string> nameList = new List<string>();

        foreach(EmptyCharacterTempleteSO item in characterList)
        {
            nameList.Add(item.characterName);
        }
        return nameList;
    }
}
