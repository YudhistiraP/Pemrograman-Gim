
using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public Item item;
        public Image image;

        public void Assign(Item assignedItem)
        {
            item = assignedItem;

            if (item is Weapon w)
            {
                image.enabled = true;
                image.sprite = w.data.icon;
            }
            else if (item is Passive p)
            {
                image.enabled = true;
                image.sprite = p.data.icon;
            }

            Debug.Log(string.Format("Assigned {0} to player.", item.name));
        }

        public void Clear()
        {
            item = null;
            image.enabled = false;
            image.sprite = null;
        }

        public bool IsEmpty()
        {
            return item == null;
        }
    }

    public List<Slot> weaponSlots = new List<Slot>(6);
    public List<Slot> passiveSlots = new List<Slot>(6);

    [System.Serializable]
    public class UpgradeUI
    {
        public TMP_Text upgradeNameDisplay;
        public TMP_Text upgradeDescriptionDisplay;
        public Image upgradeIcon;
        public Button upgradeButton;
    }

    [Header("UI Elements")]
    public List<WeaponData> availableWeapons = new List<WeaponData>();
    public List<PassiveData> availablePassives = new List<PassiveData>();
    public List<UpgradeUI> upgradeUIOptions = new List<UpgradeUI>();

    PlayerStats player;

    void Start()
    {
        player = GetComponent<PlayerStats>();
    }

    public bool Has(ItemData type)
    {
        return Get(type) != null;
    }

    public Item Get(ItemData type)
    {
        if (type is WeaponData weaponData)
            return Get(weaponData);

        if (type is PassiveData passiveData)
            return Get(passiveData);

        return null;
    }

    public Passive Get(PassiveData type)
    {
        foreach (Slot s in passiveSlots)
        {
            if (s == null || s.item == null)
                continue;

            Passive p = s.item as Passive;

            if (p != null && p.data == type)
                return p;
        }

        return null;
    }

    public Weapon Get(WeaponData type)
    {
        foreach (Slot s in weaponSlots)
        {
            if (s == null || s.item == null)
                continue;

            Weapon w = s.item as Weapon;

            if (w != null && w.data == type)
                return w;
        }

        return null;
    }

    public bool Remove(WeaponData data, bool removeUpgradeAvailability = false)
    {
        if (removeUpgradeAvailability)
            availableWeapons.Remove(data);

        for (int i = 0; i < weaponSlots.Count; i++)
        {
            Weapon w = weaponSlots[i].item as Weapon;

            if (w != null && w.data == data)
            {
                weaponSlots[i].Clear();
                w.OnUnequip();
                Destroy(w.gameObject);
                return true;
            }
        }

        return false;
    }

    public bool Remove(PassiveData data, bool removeUpgradeAvailability = false)
    {
        if (removeUpgradeAvailability)
            availablePassives.Remove(data);

        for (int i = 0; i < passiveSlots.Count; i++)
        {
            Passive p = passiveSlots[i].item as Passive;

            if (p != null && p.data == data)
            {
                passiveSlots[i].Clear();
                p.OnUnequip();
                Destroy(p.gameObject);
                player.RecalculateStats();
                return true;
            }
        }

        return false;
    }

    public bool Remove(ItemData data, bool removeUpgradeAvailability = false)
    {
        if (data is PassiveData passiveData)
            return Remove(passiveData, removeUpgradeAvailability);

        if (data is WeaponData weaponData)
            return Remove(weaponData, removeUpgradeAvailability);

        return false;
    }

    public int Add(WeaponData data)
    {
        if (Get(data) != null)
        {
            Debug.LogWarning("Weapon already exists in inventory: " + data.name);
            return -1;
        }

        int slotNum = -1;

        for (int i = 0; i < weaponSlots.Count; i++)
        {
            if (weaponSlots[i] != null && weaponSlots[i].IsEmpty())
            {
                slotNum = i;
                break;
            }
        }

        if (slotNum < 0)
            return -1;

        Type weaponType = Type.GetType(data.behaviour);

        if (weaponType == null)
        {
            Debug.LogWarning("Invalid weapon type specified for " + data.name);
            return -1;
        }

        GameObject go = new GameObject(data.baseStats.name + " Controller");
        Weapon spawnedWeapon = (Weapon)go.AddComponent(weaponType);

        spawnedWeapon.Initialise(data);
        spawnedWeapon.transform.SetParent(transform);
        spawnedWeapon.transform.localPosition = Vector2.zero;
        spawnedWeapon.OnEquip();

        weaponSlots[slotNum].Assign(spawnedWeapon);

        if (GameManager.instance != null && GameManager.instance.isChoosingUpgrade)
            GameManager.instance.EndLevelUp();

        return slotNum;
    }

    public int Add(PassiveData data)
    {
        if (Get(data) != null)
        {
            Debug.LogWarning("Passive already exists in inventory: " + data.name);
            return -1;
        }

        int slotNum = -1;

        for (int i = 0; i < passiveSlots.Count; i++)
        {
            if (passiveSlots[i] != null && passiveSlots[i].IsEmpty())
            {
                slotNum = i;
                break;
            }
        }

        if (slotNum < 0)
            return -1;

        GameObject go = new GameObject(data.baseStats.name + " Passive");
        Passive p = go.AddComponent<Passive>();

        p.Initialise(data);
        p.transform.SetParent(transform);
        p.transform.localPosition = Vector2.zero;

        passiveSlots[slotNum].Assign(p);

        if (GameManager.instance != null && GameManager.instance.isChoosingUpgrade)
            GameManager.instance.EndLevelUp();

        player.RecalculateStats();

        return slotNum;
    }

    public int Add(ItemData data)
    {
        if (data is WeaponData weaponData)
            return Add(weaponData);

        if (data is PassiveData passiveData)
            return Add(passiveData);

        return -1;
    }

    public void LevelUpWeapon(int slotIndex, int upgradeIndex)
    {
        if (slotIndex < 0 || slotIndex >= weaponSlots.Count)
            return;

        Weapon weapon = weaponSlots[slotIndex].item as Weapon;

        if (weapon == null)
            return;

        if (!weapon.DoLevelUp())
        {
            Debug.LogWarning("Failed to level up " + weapon.name);
            return;
        }

        if (GameManager.instance != null && GameManager.instance.isChoosingUpgrade)
            GameManager.instance.EndLevelUp();
    }

    public void LevelUpPassiveItem(int slotIndex, int upgradeIndex)
    {
        if (slotIndex < 0 || slotIndex >= passiveSlots.Count)
            return;

        Passive p = passiveSlots[slotIndex].item as Passive;

        if (p == null)
            return;

        if (!p.DoLevelUp())
        {
            Debug.LogWarning("Failed to level up " + p.name);
            return;
        }

        if (GameManager.instance != null && GameManager.instance.isChoosingUpgrade)
            GameManager.instance.EndLevelUp();

        player.RecalculateStats();
    }

    void ApplyUpgradeOptions()
    {
        List<WeaponData> availableWeaponUpgrades = new List<WeaponData>(availableWeapons);
        List<PassiveData> availablePassiveItemUpgrades = new List<PassiveData>(availablePassives);

        availableWeaponUpgrades.RemoveAll(data =>
        {
            if (data == null)
                return true;

            Weapon ownedWeapon = Get(data);

            return ownedWeapon != null && ownedWeapon.currentLevel >= data.maxLevel;
        });

        availablePassiveItemUpgrades.RemoveAll(data =>
        {
            if (data == null)
                return true;

            Passive ownedPassive = Get(data);

            return ownedPassive != null && ownedPassive.currentLevel >= data.maxLevel;
        });

        Debug.Log("ApplyUpgrade terpanggil");

        foreach (UpgradeUI upgradeOption in upgradeUIOptions)
        {
            upgradeOption.upgradeButton.onClick.RemoveAllListeners();

            bool canChooseWeapon = availableWeaponUpgrades.Count > 0;
            bool canChoosePassive = availablePassiveItemUpgrades.Count > 0;

            if (!canChooseWeapon && !canChoosePassive)
            {
                DisableUpgradeUI(upgradeOption);
                continue;
            }

            int upgradeType;

            if (!canChooseWeapon)
                upgradeType = 2;
            else if (!canChoosePassive)
                upgradeType = 1;
            else
                upgradeType = UnityEngine.Random.Range(1, 3);

            if (upgradeType == 1)
            {
                int randomIndex = UnityEngine.Random.Range(0, availableWeaponUpgrades.Count);
                WeaponData chosenWeaponUpgrade = availableWeaponUpgrades[randomIndex];

                availableWeaponUpgrades.RemoveAt(randomIndex);

                Weapon ownedWeapon = Get(chosenWeaponUpgrade);

                EnableUpgradeUI(upgradeOption);

                if (ownedWeapon != null)
                {
                    int slotIndex = weaponSlots.FindIndex(s => s.item == ownedWeapon);

                    upgradeOption.upgradeButton.onClick.AddListener(
                        () => LevelUpWeapon(slotIndex, slotIndex)
                    );

                    Weapon.Stats nextLevel = chosenWeaponUpgrade.GetLevelData(ownedWeapon.currentLevel + 1);

                    upgradeOption.upgradeDescriptionDisplay.text = nextLevel.description;
                    upgradeOption.upgradeNameDisplay.text = nextLevel.name;
                }
                else
                {
                    upgradeOption.upgradeButton.onClick.AddListener(
                        () => Add(chosenWeaponUpgrade)
                    );

                    upgradeOption.upgradeDescriptionDisplay.text = chosenWeaponUpgrade.baseStats.description;
                    upgradeOption.upgradeNameDisplay.text = chosenWeaponUpgrade.baseStats.name;
                }

                upgradeOption.upgradeIcon.sprite = chosenWeaponUpgrade.icon;

                Debug.Log("Upgrade terpilih: " + chosenWeaponUpgrade.name);
            }
            else
            {
                int randomIndex = UnityEngine.Random.Range(0, availablePassiveItemUpgrades.Count);
                PassiveData chosenPassiveUpgrade = availablePassiveItemUpgrades[randomIndex];

                availablePassiveItemUpgrades.RemoveAt(randomIndex);

                Passive ownedPassive = Get(chosenPassiveUpgrade);

                EnableUpgradeUI(upgradeOption);

                if (ownedPassive != null)
                {
                    int slotIndex = passiveSlots.FindIndex(s => s.item == ownedPassive);

                    upgradeOption.upgradeButton.onClick.AddListener(
                        () => LevelUpPassiveItem(slotIndex, slotIndex)
                    );

                    Passive.Modifier nextLevel = chosenPassiveUpgrade.GetLevelData(ownedPassive.currentLevel + 1);

                    upgradeOption.upgradeDescriptionDisplay.text = nextLevel.description;
                    upgradeOption.upgradeNameDisplay.text = nextLevel.name;
                }
                else
                {
                    upgradeOption.upgradeButton.onClick.AddListener(
                        () => Add(chosenPassiveUpgrade)
                    );

                    upgradeOption.upgradeDescriptionDisplay.text = chosenPassiveUpgrade.baseStats.description;
                    upgradeOption.upgradeNameDisplay.text = chosenPassiveUpgrade.baseStats.name;
                }

                upgradeOption.upgradeIcon.sprite = chosenPassiveUpgrade.icon;

                Debug.Log("Upgrade terpilih: " + chosenPassiveUpgrade.name);
            }
        }
    }

    void RemoveUpgradeOption()
    {
        foreach (UpgradeUI upgradeOption in upgradeUIOptions)
        {
            upgradeOption.upgradeButton.onClick.RemoveAllListeners();
            DisableUpgradeUI(upgradeOption);
        }
    }

    public void RemoveAndApplyUpgrades()
    {
        RemoveUpgradeOption();
        ApplyUpgradeOptions();
    }

    void DisableUpgradeUI(UpgradeUI ui)
    {
        ui.upgradeNameDisplay.transform.parent.gameObject.SetActive(false);
    }

    void EnableUpgradeUI(UpgradeUI ui)
    {
        ui.upgradeNameDisplay.transform.parent.gameObject.SetActive(true);
    }
}
