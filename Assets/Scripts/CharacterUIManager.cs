using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class CharacterUI
{
    public GameObject panel;
    public Image characterIcon;
    public TextMeshProUGUI nameText;
    public Slider healthBar;
    public Slider manaBar;
    public Image poisonIcon;
}

public class CharacterUIManager : MonoBehaviour
{
    [SerializeField] private List<CharacterUI> characterUIList = new List<CharacterUI>();
    public static CharacterUIManager instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
       
        UpdateCharacterUI();
    }

   
    public void UpdateCharacterUI()
    {
       
        if (BattleController.Instance == null)
        {
            Debug.LogWarning("BattleControllerSTOP");
            return;
        }

        List<Character> characters = BattleController.Instance.characters[0];
        Debug.Log($"Role：{characters.Count}，UI：{characterUIList.Count}");

        
        for (int i = 0; i < characterUIList.Count; i++)
        {
            CharacterUI ui = characterUIList[i];

            if (i < characters.Count)
            {
                Character character = characters[i];
                ui.panel.SetActive(true);

               
                if (ui.characterIcon != null && character.characterIcon != null)
                {
                    ui.characterIcon.sprite = character.characterIcon;
                }
               
                if (ui.nameText != null)
                {
                    ui.nameText.text = character.characterName;
                }

                bool isAlive = character.health > 0;
                ui.healthBar.gameObject.SetActive(isAlive);
                ui.manaBar.gameObject.SetActive(isAlive);

                if (isAlive)
                {
                    ui.healthBar.maxValue = character.maxHealth;
                    ui.healthBar.value = character.health;

                    ui.manaBar.maxValue = character.maxMana;
                    ui.manaBar.value = character.mana;
                }

                if (ui.poisonIcon != null)
                {
                    ui.poisonIcon.enabled = character.isPoisoned && isAlive;
                }
            }
            else
            {
               
                ui.panel.SetActive(false);
            }
        }
    }
}
