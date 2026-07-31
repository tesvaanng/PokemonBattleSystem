using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharSelectDropdownManager : MonoBehaviour
{

    public TMP_Dropdown playerSelect;
    public TMP_Dropdown enemySelect;

    private void Start()
    {
        SetDropdown(playerSelect);
        SetDropdown(enemySelect);
    }

    public CharacterRegistryList characterRegistryList;
    public void SetDropdown(TMP_Dropdown dropdown)
    {
        dropdown.ClearOptions();

        dropdown.AddOptions(characterRegistryList.GetCharacterNameList());
    }
    public GameProcessManager gameProcessManager;
    public GameObject characterTemplete;
    public void StartGame()
    {
        SetupManager.Instance.ResetSetup();

        string playerSelected = playerSelect.options[playerSelect.value].text;
        EmptyCharacterTempleteSO playerTemplete = characterRegistryList.GetTepleteByName(playerSelected);

        string enemySelected = enemySelect.options[enemySelect.value].text;
        EmptyCharacterTempleteSO enemyTemplete = characterRegistryList.GetTepleteByName(enemySelected);

        List<GameObject> selectList = new List<GameObject>();

        GameObject playerObj = Instantiate(characterTemplete);
        playerObj.tag = "Player";
        playerObj.GetComponent<Character>().InitilizeCharacterData(playerTemplete);
        selectList.Add(playerObj);

        GameObject enemyObj = Instantiate(characterTemplete);
        enemyObj.tag = "Enemy";
        enemyObj.GetComponent<Character>().InitilizeCharacterData(enemyTemplete);
        selectList.Add(enemyObj);

        gameProcessManager.ReceiveSelectedCharacterName(selectList);

        GameMenuUIManager.Instance.ActiveChooseMenu(false);
    }
}
