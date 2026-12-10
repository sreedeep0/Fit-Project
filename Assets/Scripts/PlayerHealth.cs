using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Hearts (GameObjects)")]
    public GameObject[] hearts;

    [Header("Live Status (Debug View)")]
    [SerializeField] private int currentHearts;

    public int CurrentHearts => currentHearts;

    private void Start()
    {
        currentHearts = 0;
        if (hearts != null)
        {
            foreach (GameObject heart in hearts)
            {
                if (heart != null) currentHearts++;
            }
        }
    }

    public void TakeHit()
    {
        // If blocking, this GameObject takes no damage
        PlayerTransition transition = GetComponent<PlayerTransition>();
        if (transition != null && transition.IsBlocking)
        {
            Debug.Log(gameObject.name + " blocked the hit!");
            return;
        }

        PlayerControls controls = GetComponent<PlayerControls>();
        if (controls != null && controls.isBlockPressed)
        {
            Debug.Log(gameObject.name + " blocked the hit!");
            return;
        }

        // 1. Play hit glow on the character who received the hit
        if (transition != null)
        {
            transition.PlayHitGlow();
        }
        else
        {
            SpriteGlowFade glow = GetComponent<SpriteGlowFade>();
            if (glow != null)
                glow.Play();
        }

        // Each hit removes one heart.
        LoseHeart();
    }

    public void LoseHeart()
    {
        if (currentHearts <= 0)
            return;

        currentHearts--;

        // Destroy / delete the last remaining heart GameObject in the array
        if (hearts != null)
        {
            for (int i = hearts.Length - 1; i >= 0; i--)
            {
                if (hearts[i] != null)
                {
                    GameObject heartToDestroy = hearts[i];
                    hearts[i] = null; // Clear reference
                    heartToDestroy.SetActive(false); // Immediately hide
                    Destroy(heartToDestroy); // Delete GameObject from scene
                    break;
                }
            }
        }

        Debug.Log(
            gameObject.name +
            " lost a heart! Hearts remaining: " +
            currentHearts
        );

        if (currentHearts <= 0 && GameOverManager.instance != null)
        {
            GameOverManager.instance.OnPlayerDefeated(gameObject.name);
        }
    }
}