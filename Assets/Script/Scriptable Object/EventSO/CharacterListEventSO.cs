using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TextCore.Text;
[CreateAssetMenu(menuName = "Event/CharacterListEventSO")]
public class CharacterListEventSO : ScriptableObject
{
    public UnityAction<List<Character>> OnEventRaise;

    public void RaiseEvent(List<Character> character)
    {
        OnEventRaise?.Invoke(character);
    }
}