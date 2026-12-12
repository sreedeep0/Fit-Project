using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameObject[] hearts;
    public int currentHearts;
    private PlayerControls controls;
    private PlayerTransition transition;

    private void Start()
    {
        controls = GetComponent<PlayerControls>();
        transition = GetComponent<PlayerTransition>();
        currentHearts = hearts.Length;
    }

    public void TakeHit()
    {
        if (currentHearts <= 0)
            return;

        if (controls.isBlockPressed)
            return;

        transition.PlayHitGlow();

        // With 5 hearts, the last heart is at index 4.
        currentHearts--;
        hearts[currentHearts].SetActive(false);
    }
}