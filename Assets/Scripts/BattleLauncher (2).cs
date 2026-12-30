using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleLauncher : MonoBehaviour
{
    public static BattleLauncher Instance { get; private set; }

    private void Awake()
    {
        SetupSingleton();
    }

    private void SetupSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public List<Character> Enemies { get; private set; }

    public void PrepareBattle(List<Character> enemies)
    {
        Enemies = enemies;
        LoadBattleScene();
    }

   

    public void LoadBattleScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Battle");
    }
    
    public void Launch()
    {
        BattleController.Instance.StartBattle(TeamManager.Instance.playerTeamPrefabs,Enemies);
    }
}
