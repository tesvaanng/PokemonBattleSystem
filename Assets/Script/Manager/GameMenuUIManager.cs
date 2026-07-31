using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class GameMenuUIManager : Singleton<GameMenuUIManager>
{
    public GameObject chooseCharacterMenu;
    public GameObject endGameMenu;

    protected override void Awake()
    {
        base.Awake();
    }

    public void ActiveChooseMenu(bool x)
    {
        chooseCharacterMenu.SetActive(x);
    }
    public void ActiveEndGameMenu(bool x)
    {
        if(x == false)
        {
            for (int i = 0; i < endGameMenu.transform.childCount; i++)
            {
                endGameMenu.transform.GetChild(i).gameObject.SetActive(false);
            }
            endGameMenu.SetActive(false);
        }
        else
        {
            StartCoroutine(FadeInMenu(endGameMenu));
        }
    }
    public IEnumerator FadeInMenu(GameObject menu)
    {
        Color color = Color.white;
        color.a = 0;

        menu.GetComponent<Image>().color = color;
        menu.SetActive(true);

        for (float i = 0; i <= 1; i += Time.deltaTime)
        {
            color.a = i;
            menu.GetComponent<Image>().color = color;
            yield return null;
        }
        for (int i = 0; i < menu.transform.childCount; i++)
        {
            menu.transform.GetChild(i).gameObject.SetActive(true);
        }
    }
}
