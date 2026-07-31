using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SignArrowManager : Singleton<SignArrowManager>,IPass
{
    public List<GameObject> Sign = new List<GameObject>();

    public CharacterSO characterInAction;
    public Character previousCharacter;
    Transform cam;
    public bool startSign;
    public void FinishSetup()
    {
        startSign = true;
    }

    protected override void Awake()
    {
        base.Awake();
        cam = Camera.main.transform;
    }
    private void Update()
    {
        transform.forward = cam.forward;
        if (characterInAction != null)
        {
            if(startSign == true && previousCharacter != characterInAction.character)
            {
                previousCharacter = characterInAction.character;
                transform.position = characterInAction.character.transform.position;
                foreach (var item in Sign)
                {
                    item.SetActive(true);
                }
            }
        }
    }
    public void ResetSign()
    {
        previousCharacter = null;
    }
}