using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using static UnityEditor.Progress;

public class GameProcessManager : Singleton<GameProcessManager>
{

    public List<GameObject> PlayerList;
    public List<GameObject> EnemyList;

    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;

    [Header("Call Event")]
    public CharacterListEventSO StartGameSettingEventSO;

    public bool isTest = false;
    public void ReceiveSelectedCharacterName(List<GameObject> selectList)
    {
        foreach(GameObject item in selectList)
        {
            Character character = item.transform.GetComponent<Character>();
            if(character.tag == "Player")
            {
                PlayerList.Add(item);
                item.transform.position = playerSpawnPoint.position + Vector3.up * 0.5f;
            }
            else if(character.tag == "Enemy")
            {
                EnemyList.Add(item);
                item.transform.position = enemySpawnPoint.position + Vector3.up * 0.5f;
            }
        }

        List<Character> spawnList = new List<Character>();
        foreach (GameObject item in PlayerList)
        {
            
            Character character = item.transform.GetComponent<Character>();
            spawnList.Add(character);
        }
        foreach (GameObject item in EnemyList)
        {
            Character character = item.transform.GetComponent<Character>();
            spawnList.Add(character);
        }
        StartGameSettingEventSO?.RaiseEvent(spawnList);
    }
    public void NewGame()
    {
        ResetCharacter();
        SignArrowManager.Instance.ResetSign();
        SetupManager.Instance.ResetSetup();
        BattleManager.Instance.ResetData();
        GameMenuUIManager.Instance.ActiveEndGameMenu(false);
        GameMenuUIManager.Instance.ActiveChooseMenu(true);
    }

    public void ResetCharacter()
    {
        for (int i = PlayerList.Count-1; i>=0;i--)
        {
            Destroy(PlayerList[i]);
        }
        for (int j = EnemyList.Count - 1; j >= 0; j--)
        {
            Destroy(EnemyList[j]);
        }
        PlayerList.Clear();
        EnemyList.Clear();
    }
}
