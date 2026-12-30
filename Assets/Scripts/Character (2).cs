using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    public string characterName;
    public Sprite characterIcon;
    public int health;
    public int maxHealth;
    public int attackPower;
    public int defencePower;
    public int maxMana;
    public int mana;
    [Range(0f, 1f)] public float criticalChance = 0.1f;
    public float criticalMultiplier = 2f;
    public bool isPoisoned;
    public int poisonDamage;
    public int poisonTurnsRemaining;
    public List<Spell> spells;
    public Animator anim;
    public GameObject selectionCircle;
    public GameObject hoverIndicator;
    [SerializeField] private Transform floatingTextSpawnPoint;
    [SerializeField] private GameObject floatingTextPrefab;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }


    public void Hurt(int amount, bool isCritical = false)
    {
        
        if (health > 0) anim.SetTrigger("Hit");

        int damageAmount = Mathf.Max(1, amount - defencePower);
        ShowDamageAmount(damageAmount, isCritical);
        health = Mathf.Max(health - damageAmount, 0);
        HandleDeath();
        UpdateEnemyHealthUI();
    }


    private void ShowDamageAmount(int damageAmount, bool isCritical)
    {
        string displayText = isCritical ? $"CRITICAL!\n{damageAmount}" : damageAmount.ToString();
        Color textColor = isCritical ? Color.yellow : Color.red;
        ShowFloatingText(displayText, textColor);
    }

    private void HandleDeath()
    {
        if (health == 0)
        {
            Die();
            SetSelected(false);
        }
    }

    private bool isAlreadyDead = false;

    public virtual void Die()
    {
        if (isAlreadyDead) return;
        isAlreadyDead = true;

        anim.SetBool("Dead", true);
        GetComponent<BoxCollider2D>().enabled = false;
        SetSelected(false);

        if (BattleController.Instance != null)
        {
            BattleController.Instance.RemoveCharacter(this);
        }
    }

   
    public void FreezeDead()
    {
        anim.speed = 0;
    }

    private void UpdateEnemyHealthUI()
    {
        Enemy enemy = GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.UpdateHealthBarUI();
        }
    }

    public void Heal(int amount)
    {
        int healAmount = amount;
        health = Mathf.Min(health + healAmount, maxHealth);
        ShowFloatingText(healAmount.ToString(), Color.green);
    }

    private void ShowFloatingText(string text, Color color)
    {
        if (floatingTextPrefab != null && floatingTextSpawnPoint != null)
        {
            GameObject textObj = Instantiate(floatingTextPrefab, floatingTextSpawnPoint.position, Quaternion.identity, transform);
            FloatingDamageText textScript = textObj.GetComponent<FloatingDamageText>();
            textScript.Initialize(text, color);
        }
    }

    public void Attack(Character target)
    {
        if (health <= 0) return;
        anim.SetTrigger("Attack");
        bool isCritical = DetermineCriticalHit();
        int finalDamage = CalculateFinalDamage(isCritical);
        if (isCritical)
        {
            ScreenShakeManager.Instance.Shake(0.1f, 0.2f);
        }
        target.Hurt(finalDamage, isCritical);
    }

    private bool DetermineCriticalHit()
    {
        return Random.value < criticalChance;
    }

    private int CalculateFinalDamage(bool isCritical)
    {
        return isCritical ? Mathf.RoundToInt(attackPower * criticalMultiplier) : attackPower;
    }

    public bool CastSpell(Spell spell, Character targetCharacter)
    {
        if (health <= 0) return false;
        if (mana < spell.manaCost) return false;
        Spell spellToCast = Instantiate(spell, transform.position, Quaternion.identity);
        mana -= spell.manaCost;
        spellToCast.Cast(targetCharacter);
        anim.SetTrigger("Attack");
        return true;
    }

    public void ApplyPoison(int newDamage, int newTurns)
    {
        if (isPoisoned)
        {
            poisonDamage += newDamage;
            poisonTurnsRemaining += newTurns;
        }
        else
        {
            isPoisoned = true;
            poisonDamage = newDamage;
            poisonTurnsRemaining = newTurns;
        }
        ShowFloatingText("Poisoned!", Color.green);
    }

    public void HandlePoisonEffect()
    {
        if (isPoisoned && poisonTurnsRemaining > 0)
        {
            ApplyPoisonDamage();
            poisonTurnsRemaining--;
            if (health <= 0)
            {
                health = 0;
                Die();
            }
            else if (poisonTurnsRemaining <= 0)
            {
                ClearPoison();
            }
        }
    }

    private void ApplyPoisonDamage()
    {
        health -= poisonDamage;
        ShowFloatingText("Poison " + poisonDamage, Color.magenta);
    }

    private void ClearPoison()
    {
        isPoisoned = false;
        poisonDamage = 0;
    }

    public void ShowHoverIndicator(bool state)
    {
        hoverIndicator.SetActive(state);
    }

    public void SetSelected(bool isSelected)
    {
        if (selectionCircle != null)
        {
            selectionCircle.SetActive(isSelected);
        }
    }


    public void Hurt(int damage)
    {
        
        if (health > 0) anim.SetTrigger("Hit");

        health = Mathf.Max(0, health - damage);
        HandleDeath();
        CharacterUIManager.instance.UpdateCharacterUI();
    }



}
