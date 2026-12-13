using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameObject[] hearts;
    public int currentHearts;

    private PlayerControls controls;
    private SpriteGlowFade hitGlow;

    private void Start()     //start function
    {
        controls = GetComponent<PlayerControls>();
        hitGlow = GetComponent<SpriteGlowFade>();
        currentHearts = hearts.Length;
    }

    public void TakeHit()
    {
        if (controls.isBlockPressed)
            return;

        hitGlow.PlayHitGlow();

        currentHearts--;
        hearts[currentHearts].SetActive(false);
    }
}