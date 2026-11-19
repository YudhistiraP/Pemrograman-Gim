using NUnit.Framework;
using TMPro;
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
        GameOver
    }

    public GameState currentState;
    public GameState previousState;

    [Header("Screens")]
    public GameObject pauseScreen;
    public GameObject resultScreen;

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
    public List<Image> finalWeaponUI = new List<Image>(6);
    public List<Image> finalItemUI = new List<Image>(6);


    public bool isGameOver = false;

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
    }

    public void GameOver()
    {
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

}
