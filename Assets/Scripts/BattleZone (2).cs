using System.Collections.Generic;
using UnityEngine;

public class BattleZone : MonoBehaviour
{
    [Header("Enemies Setup")]
    [SerializeField] private List<Character> enemies;

  

    private bool hasLaunched = false;

    public void Launch()
    {
        PrepareBattle();
    }

    private void PrepareBattle()
    {
        BattleLauncher.Instance.PrepareBattle(enemies);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasLaunched && other.CompareTag("Character"))
        {
            hasLaunched = true;
            Launch();
        }
    }
}
