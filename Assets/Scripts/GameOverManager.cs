using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject gameOverCanvas;
    public GameObject mbWinText;
    public GameObject pkWinText;
    public GameObject restartText;

    [Header("Player Health References")]
    public PlayerHealth mbHealth;
    public PlayerHealth pkHealth;
    [SerializeField] private AudioClip mbCLIP;
    [SerializeField] private AudioClip pkCLIP;


    private bool isGameOver = false;

    private void Start()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (isGameOver)
        {
            // Press R to restart after the match ends.
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }
            // Skip the health checks once a winner has been decided.
            return;
        }

        // If MB loses all hearts -> PK wins
        if (mbHealth.currentHearts <= 0)
        {
            PKWins();
        }
        // If PK loses all hearts -> MB wins
        else if (pkHealth.currentHearts <= 0)
        {
            MBWins();
        }
    }

    public void MBWins()
    {
        SoundFXManager.instance.PlaySoundFXClip(mbCLIP, transform, 1f);
        TriggerGameOver(mbWinText);
    }

    public void PKWins()
    {
        SoundFXManager.instance.PlaySoundFXClip(pkCLIP, transform, 0.25f);
        TriggerGameOver(pkWinText);
    }

    private void TriggerGameOver(GameObject winTextToActivate)
    {
        isGameOver = true;
        gameOverCanvas.SetActive(true);
        winTextToActivate.SetActive(true);

        // If no dedicated restart text object is assigned, append a hint to the win text
        if (restartText == null)
        {
            TextMeshProUGUI tmp = winTextToActivate.GetComponent<TextMeshProUGUI>();
            if (tmp != null && !tmp.text.Contains("Restart"))
            {
                tmp.text += "\n<size=35%><color=#FFE600>Press [R] to Restart</color></size>";
            }
        }

        if (restartText != null)
        {
            restartText.SetActive(true);
        }
        // Pause the game
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Must unpause before loading scene
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }
}