using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleController : MonoBehaviour
{
    public static BattleController Instance { get; private set; }
    public Dictionary<int, List<Character>> characters = new Dictionary<int, List<Character>>();
    public int characterTurnIndex;
    public Spell playerSelectedSpell;
    public bool playerIsAttacking;
    [SerializeField] private BattleSpawnPoint[] spawnPoints;
    private int actionTurn;
    public bool autoBattleEnabled = false;
    public float autoBattleSpeedMultiplier = 1f;
    public TMPro.TextMeshProUGUI speedButtonText;

    private void Start()
    {
        InitializeSingleton();
        InitializeBattleData();
        LaunchBattle();
        CharacterUIManager.instance.UpdateCharacterUI();
    }

    private void InitializeSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    private void InitializeBattleData()
    {
        characters.Add(0, new List<Character>());
        characters.Add(1, new List<Character>());
    }

    private void LaunchBattle()
    {
        BattleLauncher.Instance.Launch();
    }

    private void NextTurn()
    {
        actionTurn = (actionTurn == 0) ? 1 : 0;
    }

    private void NextAction()
    {
        if (!AreBothTeamsAlive())
        {
            Debug.Log("Battle over!");
            return;
        }
        ResetPlayerInput();
        AdvanceTurnIndex();
        DeselectAllCharacters();
        Character currentCharacter = GetCurrentCharacter();

        if (currentCharacter != null)
        {
            currentCharacter.SetSelected(true);
            currentCharacter.HandlePoisonEffect();

            
            if (!characters[actionTurn].Contains(currentCharacter))
            {
                Debug.Log(currentCharacter.characterName + " died from poison!");
                CheckBattleOutcome();
                
                characterTurnIndex = Mathf.Max(-1, characterTurnIndex - 1);
                StartCoroutine(WaitAndContinue(1f));
                return;
            }
            ExecuteTurnForCurrentCharacter(currentCharacter);
        }
        else
        {
            Debug.LogWarning("No valid character found for this turn.");
            NextAction();
        }
    }

    private bool AreBothTeamsAlive()
    {
        return characters[0].Count > 0 && characters[1].Count > 0;
    }

    private void ResetPlayerInput()
    {
        playerSelectedSpell = null;
        playerIsAttacking = false;
    }

    private void AdvanceTurnIndex()
    {
        characterTurnIndex++;
        if (characterTurnIndex >= characters[actionTurn].Count)
        {
            NextTurn();
            characterTurnIndex = 0;
        }
    }

    private void DeselectAllCharacters()
    {
        foreach (Character character in characters[0])
        {
            if (character != null)
                character.SetSelected(false);
        }
        foreach (Character character in characters[1])
        {
            if (character != null)
                character.SetSelected(false);
        }
    }

    private void ExecuteTurnForCurrentCharacter(Character currentCharacter)
    {
        switch (actionTurn)
        {
            case 0:
                if (autoBattleEnabled)
                {
                    ActionButtonManager.instance.ToggleActionState(false);
                    StartCoroutine(PerformAutoPlayerTurn(currentCharacter));
                }
                else
                {
                    ActionButtonManager.instance.ToggleActionState(true);
                    SpellPanelManager.instance.BuildSpellList(currentCharacter.spells);
                }
                break;
            case 1:
                StartCoroutine(PerformAct());
                ActionButtonManager.instance.ToggleActionState(false);
                break;
        }
    }

    private IEnumerator PerformAct()
    {
        yield return new WaitForSeconds(1f);
        Character current = GetCurrentCharacter();
        if (current != null && current.health > 0)
        {
            Enemy enemy = current.GetComponent<Enemy>();
            if (enemy != null)
                enemy.Act();
            else
                Debug.LogWarning("Enemy component missing on character.");
        }
        else
        {
            Debug.LogWarning("No valid current character for enemy turn.");
        }
        CharacterUIManager.instance.UpdateCharacterUI();
        yield return new WaitForSeconds(2f);
        NextAction();
    }

    private IEnumerator PerformAutoPlayerTurn(Character character)
    {
        yield return new WaitForSeconds(1f / autoBattleSpeedMultiplier);
        if (AttemptAutoSpellCast(character))
            yield break;
        Character attackTarget = GetWeakestEnemy();
        if (attackTarget != null)
            character.Attack(attackTarget);
        CharacterUIManager.instance.UpdateCharacterUI();
        CheckBattleOutcome();
        yield return new WaitForSeconds(1f / autoBattleSpeedMultiplier);
        NextAction();
    }

    private bool AttemptAutoSpellCast(Character character)
    {
        if (character.spells != null && character.spells.Count > 0 && character.mana > 0)
        {
            Spell randomSpell = character.spells[Random.Range(0, character.spells.Count)];
            Character target = (randomSpell.spellType == Spell.SpellType.Heal)
                ? GetRandomPlayer()
                : GetWeakestEnemy();
            if (target != null && character.CastSpell(randomSpell, target))
            {
                CharacterUIManager.instance.UpdateCharacterUI();
                CheckBattleOutcome();
                StartCoroutine(WaitAndContinue(1f / autoBattleSpeedMultiplier));
                return true;
            }
        }
        return false;
    }

    public void SelectCharacter(Character character)
    {
        Character currentCharacter = GetCurrentCharacter();
        if (playerIsAttacking)
        {
            if (IsAttackingOwnTeam(currentCharacter, character))
                return;
            DoAttack(currentCharacter, character);
        }
        else if (playerSelectedSpell != null)
        {
            HandleSpellCasting(currentCharacter, character);
        }
    }

    private bool IsAttackingOwnTeam(Character currentCharacter, Character target)
    {
        if (characters[0].Contains(currentCharacter) && characters[0].Contains(target))
        {
            Debug.Log("Can't attack your own team!");
            return true;
        }
        return false;
    }

    public void DoAttack(Character attacker, Character target)
    {
        attacker.Attack(target);
        CheckBattleOutcome();
        if (actionTurn == 0)
            NextAction();
    }

    private void HandleSpellCasting(Character caster, Character target)
    {
        if (playerSelectedSpell.isAoE)
        {
            if (caster.CastSpell(playerSelectedSpell, null))
            {
                CharacterUIManager.instance.UpdateCharacterUI();
                CheckBattleOutcome();
                NextAction();
            }
            else
            {
                Debug.LogWarning("Not enough mana to cast that AoE spell!");
            }
            return;
        }
        bool isHealingSpell = playerSelectedSpell.spellType == Spell.SpellType.Heal;
        if (isHealingSpell && !characters[0].Contains(target))
        {
            Debug.Log("Can only heal allies!");
            return;
        }
        else if (!isHealingSpell && characters[0].Contains(caster) && characters[0].Contains(target))
        {
            Debug.Log("Can't cast attack spells on teammates!");
            return;
        }
        if (caster.CastSpell(playerSelectedSpell, target))
        {
            CharacterUIManager.instance.UpdateCharacterUI();
            CheckBattleOutcome();
            NextAction();
        }
        else
        {
            Debug.LogWarning("Not enough mana to cast that spell!");
        }
    }

    public void StartBattle(List<GameObject> playerPrefabs, List<Character> enemies)
    {
        Debug.Log("Setup battle!");
        SpawnPlayerCharacters(playerPrefabs);
        SpawnEnemyCharacters(enemies);
        StartCoroutine(StartBattleRoutine());
        characterTurnIndex = -1;
        actionTurn = 0;
        NextAction();
    }

    private void SpawnPlayerCharacters(List<GameObject> playerPrefabs)
    {
        for (int i = 0; i < playerPrefabs.Count; i++)
        {
            int spawnIndex = i + 5;
            if (spawnIndex < spawnPoints.Length && spawnPoints[spawnIndex] != null)
            {
                GameObject prefab = playerPrefabs[i];
                Character prefabChar = prefab.GetComponent<Character>();
                BattleSpawnPoint spawnPoint = spawnPoints[spawnIndex].GetComponent<BattleSpawnPoint>();
                Character spawnedChar = spawnPoint.Spawn(prefabChar);
                characters[0].Add(spawnedChar);
            }
        }
    }

    private void SpawnEnemyCharacters(List<Character> enemies)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (spawnPoints[i] != null)
            {
                Character enemyCharacter = spawnPoints[i].Spawn(enemies[i]);
                if (enemyCharacter != null)
                {
                    characters[1].Add(enemyCharacter);
                }
                else
                {
                    Debug.LogError("Failed to spawn enemy character at index " + i);
                }
            }
        }
    }

    private IEnumerator StartBattleRoutine()
    {
        yield return StartCoroutine(FadeController.instance.FadeIn(1.5f));
    }

   
    public void RemoveCharacter(Character character)
    {
        
        if (characters[0].Contains(character))
        {
            int index = characters[0].IndexOf(character);
            characters[0].Remove(character);
            
            if (actionTurn == 0 && index < characterTurnIndex)
            {
                characterTurnIndex--;
            }
        }
        
        else if (characters[1].Contains(character))
        {
            int index = characters[1].IndexOf(character);
            characters[1].Remove(character);
            if (actionTurn == 1 && index < characterTurnIndex)
            {
                characterTurnIndex--;
            }
        }
    }

    public Character GetCurrentCharacter()
    {
        if (characters[actionTurn].Count == 0)
            return null;
     
        if (characterTurnIndex >= characters[actionTurn].Count)
            characterTurnIndex = 0;
        return characters[actionTurn][characterTurnIndex];
    }

    public Character GetRandomPlayer()
    {
        if (characters[0].Count == 0) return null;
       
        return characters[0][Random.Range(0, characters[0].Count)];
    }

    public Character GetWeakestEnemy()
    {
        if (characters[1].Count == 0) return null;
        Character weakestEnemy = characters[1][0];
        foreach (Character character in characters[1])
        {
            if (character.health < weakestEnemy.health)
            {
                weakestEnemy = character;
            }
        }
        return weakestEnemy;
    }

    private void CheckBattleOutcome()
    {
        if (characters[0].Count == 0)
            EndBattle(false);
        else if (characters[1].Count == 0)
            EndBattle(true);
    }

    private void EndBattle(bool playerWon)
    {
        StartCoroutine(EndBattleCoroutine(playerWon));
    }

    private IEnumerator EndBattleCoroutine(bool playerWon)
    {
        Debug.Log(playerWon ? "You won the battle!" : "You lost the battle!");
        Time.timeScale = 0.5f;
        yield return StartCoroutine(FadeController.instance.FadeOut(1.5f));
        yield return new WaitForSeconds(0.5f);
        BattleResultController.Instance.ShowEndScreen(playerWon);
        enabled = false;
        Time.timeScale = 1f;
        autoBattleSpeedMultiplier = 1f;
        if (speedButtonText != null)
            speedButtonText.text = "Speed x1";
    }

    public void ToggleAutoBattle()
    {
        autoBattleEnabled = !autoBattleEnabled;
        Debug.Log("Auto Battle " + (autoBattleEnabled ? "Enabled" : "Disabled"));
        if (autoBattleEnabled && actionTurn == 0)
        {
            ActionButtonManager.instance.ToggleActionState(false);
            StopAllCoroutines();
            Character current = GetCurrentCharacter();
            if (current != null)
                StartCoroutine(PerformAutoPlayerTurn(current));
        }
    }

    public void CycleAutoBattleSpeed()
    {
        if (!autoBattleEnabled)
        {
            Debug.Log("Auto battle must be enabled to change speed.");
            return;
        }
        if (autoBattleSpeedMultiplier == 1f)
            autoBattleSpeedMultiplier = 2f;
        else if (autoBattleSpeedMultiplier == 2f)
            autoBattleSpeedMultiplier = 3f;
        else
            autoBattleSpeedMultiplier = 1f;
        Time.timeScale = autoBattleSpeedMultiplier;
        if (speedButtonText != null)
            speedButtonText.text = "Speed x" + autoBattleSpeedMultiplier.ToString("0");
        Debug.Log("Auto Battle Speed set to " + autoBattleSpeedMultiplier + "x");
    }

    private IEnumerator WaitAndContinue(float delay)
    {
        yield return new WaitForSeconds(delay);
        NextAction();
    }
}
