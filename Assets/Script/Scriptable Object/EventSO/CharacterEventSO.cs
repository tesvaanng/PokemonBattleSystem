using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TextCore.Text;
[CreateAssetMenu(menuName = "Event/CharacterEventSO")]
public class CharacterEventSO : ScriptableObject
{
    public UnityAction<Character> OnEventRaise;

    public void RaiseEvent(Character character)
    {
        OnEventRaise?.Invoke(character);
        Debug.Log("Raise Character Event");
    }
}