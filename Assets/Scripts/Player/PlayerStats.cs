using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    public CharacterScriptableObject characterData;

    //Current Stats
    
    float currentHealth;    
    float currentMight;    
    float currentProjectileSpeed;    
    float currentMovementSpeed;    
    float currentRegenerationRate;    
    float currentMagnet;


    public ParticleSystem damageEffect;
    #region Current Stats Properties
    public float CurrentHealth
    {
        get { return currentHealth; }
        set
        {
            if(currentHealth != value)
            {
                currentHealth = value;
                if(GameManager.instance != null)
                {
                    GameManager.instance.currentHealthDisplay.text = "Health : " + currentHealth;
                }
            }
        }
    }

    public float CurrentMight
    {
        get { return currentMight; }
        set
        {
            if (currentMight != value)
            {
                currentMight = value;
                if (GameManager.instance != null)
                {
                    GameManager.instance.currentMightDisplay.text = "Might : " + currentMight;
                }
            }
        }
    }

    public float CurrentProjectileSpeed
    {
        get { return currentProjectileSpeed; }
        set
        {
            if (currentProjectileSpeed != value)
            {
                currentProjectileSpeed = value;
                if (GameManager.instance != null)
                {
                    GameManager.instance.currentProjectileSpeedDisplay.text = "Proj. Speed : " + currentProjectileSpeed;
                }
            }
        }
    }

    public float CurrentMovementSpeed
    {
        get { return currentMovementSpeed; }
        set
        {
            if (currentMovementSpeed != value)
            {
                currentMovementSpeed = value;
                if (GameManager.instance != null)
                {
                    GameManager.instance.currentMovementSpeedDisplay.text = "Mov. Speed : " + currentMovementSpeed;
                }

            }
        }
    }

    public float CurrentRegenerationRate
    {
        get { return currentRegenerationRate; }
        set
        {
            if (currentRegenerationRate != value)
            {
                currentRegenerationRate = value;
                if (GameManager.instance != null)
                {
                    GameManager.instance.currentRegenerationDisplay.text = "Regeneration : " + currentRegenerationRate;
                }
            }
        }
    }

    public float CurrentMagnet
    {
        get { return currentMagnet; }
        set
        {
            if (currentMagnet != value)
            {
                currentMagnet = value;
                if (GameManager.instance != null)
                {
                    GameManager.instance.currentMagnetDisplay.text = "Magnet : " + currentMagnet;
                }
            }
        }
    }
    #endregion

    [Header("Experience/Level")]
    public int experience = 0;
    public int level = 1;
    public int experienceCap;

    [System.Serializable]
    public class LevelRange
    {
        public int startLevel;
        public int endLevel;
        public int experienceCapIncrease;
    }

    [Header("I-Frames")]
    public float invincibilityDuration;
    float invincibilityTimer;
    bool isInvincible;

    public List<LevelRange> levelRanges;

    InventoryManager inventory;
    public int weaponIndex;
    public int itemIndex;

    [Header("UI")]
    public Image healthBar;
    public Image expBar;
    public TextMeshProUGUI levelText;


    private void Awake()
    {
        characterData = CharacterSelector.GetData();
        CharacterSelector.instance.DestroySingleton();

        inventory = GetComponent<InventoryManager>();

    
        CurrentHealth = characterData.MaxHealth;
        CurrentMight = characterData.Might;
        CurrentProjectileSpeed = characterData.ProjectileSpeed;
        CurrentMovementSpeed = characterData.MovementSpeed;
        CurrentRegenerationRate = characterData.RegenerationRate;
        CurrentMagnet = characterData.Magnet;

        SpawnWeapon(characterData.StartingWeapon);
        
    }

    private void Start()
    {
        experienceCap = levelRanges[0].experienceCapIncrease;

        GameManager.instance.currentHealthDisplay.text = "Health : " + currentHealth;
        GameManager.instance.currentMightDisplay.text = "Might : " + currentMight;
        GameManager.instance.currentProjectileSpeedDisplay.text = "Proj. Speed : " + currentProjectileSpeed;
        GameManager.instance.currentMovementSpeedDisplay.text = "Mov. Speed : " + currentMovementSpeed;
        GameManager.instance.currentRegenerationDisplay.text = "Regeneration : " + currentRegenerationRate;
        GameManager.instance.currentMagnetDisplay.text = "Magnet : " + currentMagnet;

        GameManager.instance.AssignChosenCharacterUI(characterData);

        UpdateHealthBar();
        UpdateExpBar();
        UpdateLvlDisplay();

    }

    void Update()
    {
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
        }
        else if(isInvincible)
        {
            isInvincible = false;
        }

        Recover();
    }

    public void IncreaseExperience(int amount)
    {
        experience += amount;
        LevelUpChecker();
        UpdateExpBar();
    }

    void LevelUpChecker()
    {
        if(experience >= experienceCap)
        {
            level++;
            experience -= experienceCap;

            int experienceCapIncrease = 0;
            foreach (LevelRange range in levelRanges)
            {
                if (level >= range.startLevel && level <= range.endLevel)
                {
                    experienceCapIncrease = range.experienceCapIncrease;
                    break;
                }
            }
            experienceCap += experienceCapIncrease;

            UpdateLvlDisplay();

            GameManager.instance.StartLevelUp();
        }
    }

    
    public void TakeDamage(float dmg)
    {
        if(!isInvincible)
        {
            CurrentHealth -= dmg;

            if (damageEffect) Instantiate(damageEffect, transform.position, Quaternion.identity);

            invincibilityTimer = invincibilityDuration;
            isInvincible = true;

            if (CurrentHealth <= 0)
            {
                Die();
            }
            UpdateHealthBar();

        }    
        
    }

    public void RecalculateStats()
    {

    }
    public void Die()
    {

        if (!GameManager.instance.isGameOver)
        {
            GameManager.instance.AssignLevelReached(level);
            GameManager.instance.AssignFinalLoadout(inventory.weaponUISlots, inventory.itemUISlots);
            GameManager.instance.GameOver();
        }
    }

    public void RestoreHealth(float amount)
    {
        if (CurrentHealth < characterData.MaxHealth)
        {
            CurrentHealth += amount;
            if(CurrentHealth > characterData.MaxHealth)
            {
                CurrentHealth = characterData.MaxHealth;
            }
        }
    }

    void Recover()
    {
        if(CurrentHealth < characterData.MaxHealth)
        {
            CurrentHealth += CurrentRegenerationRate * Time.deltaTime;
            if(CurrentHealth > characterData.MaxHealth)
            {
                CurrentHealth = characterData.MaxHealth;
            }
            
        }
    }

    public void SpawnWeapon(GameObject weapon)
    {

        if(weaponIndex >= inventory.weaponSlots.Count - 1)
        {
            Debug.LogError("Inventory Full");
            return;
        }
        GameObject spawnedWeapon = Instantiate(weapon, transform.position, Quaternion.identity);
        spawnedWeapon.transform.SetParent(transform);
        inventory.AddWeapon(weaponIndex, spawnedWeapon.GetComponent<WeaponController>());

        weaponIndex++;
    }

    public void SpawnItem(GameObject item)
    {

        if (itemIndex >= inventory.itemSlots.Count - 1)
        {
            Debug.LogError("Inventory Full");
            return;
        }
        GameObject spawnedItem = Instantiate(item, transform.position, Quaternion.identity);
        spawnedItem.transform.SetParent(transform);
        inventory.AddPassiveItem(itemIndex, spawnedItem.GetComponent<PassiveItem>());

        itemIndex++;
    }

    void UpdateHealthBar()
    {
        healthBar.fillAmount = currentHealth / characterData.MaxHealth;
    }

    void UpdateExpBar()
    {
        expBar.fillAmount = (float)experience / experienceCap;
    }

    void UpdateLvlDisplay()
    {
        levelText.text = "Lvl " + level.ToString();
    }

}
