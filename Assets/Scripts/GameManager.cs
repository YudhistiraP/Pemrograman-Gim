using NUnit.Framework;
using TMPro;
using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public enum GameState
    {
        Gameplay,
        Paused,
        GameOver,
        LevelUp
    }

    public GameState currentState;
    public GameState previousState;

    [Header("Damage Text Settings")]
    public Canvas damageTextCanvas;
    public float textFontSize = 20;
    public TMP_FontAsset textFont;
    public Camera referenceCamera;

    [Header("Screens")]
    public GameObject pauseScreen;
    public GameObject resultScreen;
    public GameObject levelUpScreen;

    [Header("Current Stats")]
    public TextMeshProUGUI currentHealthDisplay;
    public TextMeshProUGUI currentMightDisplay;
    public TextMeshProUGUI currentMovementSpeedDisplay;
    public TextMeshProUGUI currentRegenerationDisplay;
    public TextMeshProUGUI currentProjectileSpeedDisplay;
    public TextMeshProUGUI currentMagnetDisplay;

    [Header("Result Screen")]
    public Image chosenCharacterImage;
    public TextMeshProUGUI chosenCharacterName;
    public TextMeshProUGUI levelDisplay;
    public TextMeshProUGUI timeSurvivedDisplay;
    public List<Image> finalWeaponUI = new List<Image>(6);
    public List<Image> finalItemUI = new List<Image>(6);

    [Header("Stopwatch")]
    public float timeLimit;
    float stopwatch;
    public TextMeshProUGUI stopwatchDisplay;


    public bool isGameOver = false;
    public bool isChoosingUpgrade;
    public GameObject playerObject;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("Extra " + this + " Deleted");
            Destroy(gameObject);
        }
        DisableScreens();
    }
    void Update()
    {
        
        switch (currentState)
        {
            case GameState.Gameplay:
                CheckPauseAndResume();
                UpdateStopWatch();
                break;
            case GameState.GameOver:
                if (!isGameOver)
                {
                    isGameOver = true;
                    Time.timeScale = 0f;
                    Debug.Log("Game over");
                    DisplayResults();
                }
                break;
            case GameState.Paused:
                CheckPauseAndResume();
                break;
            case GameState.LevelUp:
                if (!isChoosingUpgrade)
                {
                    isChoosingUpgrade = true;
                    Time.timeScale = 0f;
                    Debug.Log("upgrade");
                    levelUpScreen.SetActive(true);
                }
                break;
            default:
                Debug.LogWarning("State does not exist");
                break;
        }
    }

    public void ChangeState(GameState newState)
    {
        currentState = newState;
    }
    public void PauseGame()
    {
        if(currentState != GameState.Paused)
        {
            previousState = currentState;
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;
            pauseScreen.SetActive(true);
            Debug.Log("Game is pause");
        }
        
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            ChangeState(previousState);
            Time.timeScale = 1f;
            pauseScreen.SetActive(false);
            Debug.Log("Game is pause");
        }
    }

    void CheckPauseAndResume()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(currentState == GameState.Paused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    void DisableScreens()
    {
        pauseScreen.SetActive(false);
        resultScreen.SetActive(false);
        levelUpScreen.SetActive(false);
    }

    public void GameOver()
    {
        timeSurvivedDisplay.text = stopwatchDisplay.text;
        ChangeState(GameState.GameOver);
    }

    void DisplayResults()
    {
        resultScreen.SetActive(true);
    }

    public void AssignChosenCharacterUI(CharacterScriptableObject chosenCharacterData)
    {
        chosenCharacterImage.sprite = chosenCharacterData.Icon;
        chosenCharacterName.text = chosenCharacterData.name;
    }

    public void AssignLevelReached(int levelReachedData)
    {
        levelDisplay.text = levelReachedData.ToString();
    }

    public void AssignFinalLoadout(List<Image> finalWeaponData, List<Image> finalItemData)
    {
        if(finalWeaponData.Count != finalWeaponUI.Count || finalItemData.Count != finalItemUI.Count)
        {
            Debug.Log("final loadout different length");
            return;
        }
        for (int i = 0; i < finalWeaponUI.Count; i++)
        {
            if (finalWeaponData[i].sprite)
            {
                finalWeaponUI[i].enabled = true;
                finalWeaponUI[i].sprite = finalWeaponData[i].sprite;
            }
            else
            {
                finalWeaponUI[i].enabled = false;
            }
        }
                
        for (int i = 0; i < finalItemUI.Count; i++)
        {
            if (finalItemData[i].sprite)
            {
                finalItemUI[i].enabled = true;
                finalItemUI[i].sprite = finalItemData[i].sprite;
            }
            else
            {
                finalItemUI[i].enabled = false;
            }
        }
    }

    void UpdateStopWatch()
    {
        stopwatch += Time.deltaTime;

        UpdateStopwatchDisplay();

        if(stopwatch >= timeLimit)
        {
            playerObject.SendMessage("Die");
        }
    }

    void UpdateStopwatchDisplay()
    {
        int minutes = Mathf.FloorToInt(stopwatch / 60);
        int seconds = Mathf.FloorToInt(stopwatch % 60);

        stopwatchDisplay.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StartLevelUp()
    {
        ChangeState(GameState.LevelUp);
        playerObject.SendMessage("RemoveAndApplyUpgrades");
    }

    public void EndLevelUp()
    {
        isChoosingUpgrade = false;
        Time.timeScale = 1f;
        levelUpScreen.SetActive(false);
        ChangeState(GameState.Gameplay);
    }

    IEnumerator GenerateFloatingTextCoroutine(string text, Transform target, float duration = 1f, float speed = 50f)
    {
        if (target == null) yield break;

        GameObject textObj = new GameObject("Damage Floating Text");
        RectTransform rect = textObj.AddComponent<RectTransform>();
        TextMeshProUGUI tmPro = textObj.AddComponent<TextMeshProUGUI>();

        tmPro.text = text;
        tmPro.horizontalAlignment = HorizontalAlignmentOptions.Center;
        tmPro.verticalAlignment = VerticalAlignmentOptions.Middle;
        tmPro.fontSize = textFontSize;

        if (textFont)
            tmPro.font = textFont;

        Vector3 worldPosition = target.position;

        textObj.transform.SetParent(
            instance.damageTextCanvas.transform,
            false
        );

        rect.position = referenceCamera.WorldToScreenPoint(worldPosition);

        WaitForEndOfFrame wait = new WaitForEndOfFrame();

        float t = 0;
        float yOffset = 0;

        while (t < duration)
        {
            yield return wait;

            t += Time.deltaTime;

            if (textObj == null)
                yield break;

            float alpha = Mathf.Clamp01(1 - t / duration);

            tmPro.color = new Color(
                tmPro.color.r,
                tmPro.color.g,
                tmPro.color.b,
                alpha
            );

            yOffset += speed * Time.deltaTime;

            rect.position = referenceCamera.WorldToScreenPoint(
                worldPosition + new Vector3(0, yOffset, 0)
            );
        }

        Destroy(textObj);
    }

    public static void GenerateFloatingText(string text, Transform target, float duration = 1f,float speed = 1f)
    {
        if (!instance.damageTextCanvas) return;

        if (!instance.referenceCamera) instance.referenceCamera = Camera.main;
        instance.StartCoroutine(instance.GenerateFloatingTextCoroutine(
            text, target, duration, speed
        ));
    }

    
}
