using UnityEngine;

public class PlayerTransition : MonoBehaviour
{
    [Header("Character States")]
    public GameObject idle;
    public GameObject run;
    public GameObject punch;
    public GameObject kick;
    public GameObject block;

    [Header("Hit Glow Settings")]
    public Material glowMaterial;
    public Color hitGlowColor = Color.white;
    public float hitGlowIntensity = 2f;
    public float hitGlowDuration = 0.15f;

    private PlayerControls playerControls;
    private SpriteGlowFade hitGlow;
    private bool isAttacking;
    private bool currentAttackIsPunch;
    private float attackElapsed;
    private bool blockHeld;

    void Start()
    {
        playerControls = GetComponent<PlayerControls>();
        ShowPose(idle);
        EnsureHitGlow();
    }

    void Update()
    {
        if (isAttacking)
        {
            attackElapsed = attackElapsed + Time.deltaTime;
            if ((currentAttackIsPunch && attackElapsed >= playerControls.punchTime) || (!currentAttackIsPunch && attackElapsed >= playerControls.kickTime))
            {
                FinishAttack();
            }
            return;
        }

        if (blockHeld)
        {
            return;
        }

        if (Mathf.Abs(playerControls.horizontal) > 0.01f) //checks if the player is moving
        {
            ShowPose(run);
        }
        else
        {
            ShowPose(idle);
        }

    }

    public void OnBlockPressed()
    {
        if (isAttacking)
        {
            return;
        }

        blockHeld = true;
        ShowPose(idle);
        block.SetActive(true);
    }

    public void OnBlockReleased()
    {
        if (!blockHeld)
        {
            return;
        }

        blockHeld = false;
        ShowPose(idle);
    }

    public void OnPunchPressed()
    {
        if (blockHeld || isAttacking)
        {
            return;
        }
        TriggerPunch();
    }
    public void TriggerPunch()
    {
        if (!blockHeld && !isAttacking)
        {
            StartAttack(true);
        }
    }
    public void OnKickPressed()
    {
        if (blockHeld || isAttacking)
        {
            return;
        }

        TriggerKick();
    }
    public void TriggerKick()
    {
        if (!blockHeld && !isAttacking)
        {
            StartAttack(false);
        }
    }

    // Start timing the new attack.
    void StartAttack(bool isPunch)
    {
        isAttacking = true;
        currentAttackIsPunch = isPunch;
        attackElapsed = 0f;
        if (isPunch)
        {
            ShowPose(punch);
        }
        else
        {
            ShowPose(kick);
        }
    }

    void FinishAttack()
    {
        isAttacking = false;
        ShowPose(idle);
    }

    // Only the selected pose is visible. Blocking adds the shield separately.
    void ShowPose(GameObject pose)
    {
        idle.SetActive(pose == idle);
        run.SetActive(pose == run);
        punch.SetActive(pose == punch);
        kick.SetActive(pose == kick);
        block.SetActive(false);
    }

    public void PlayHitGlow()
    {
        hitGlow.Play();
    }

    void EnsureHitGlow()
    {
        hitGlow = GetComponent<SpriteGlowFade>();
        if (hitGlow == null)
        {
            hitGlow = gameObject.AddComponent<SpriteGlowFade>();
        }

        if (hitGlow.glowMaterial == null)
        {
            hitGlow.glowMaterial = glowMaterial;
        }
        hitGlow.glowColor = hitGlowColor;
        hitGlow.glowIntensity = hitGlowIntensity;
        hitGlow.fadeDuration = hitGlowDuration;
        hitGlow.enabled = true;
    }
}