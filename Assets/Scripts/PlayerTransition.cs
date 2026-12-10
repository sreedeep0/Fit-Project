using UnityEngine;

public class PlayerTransition : MonoBehaviour
{
    [Header("Character States")]
    public GameObject idle;
    public GameObject run;
    public GameObject punch;
    public GameObject kick;
    public GameObject block;

    [Header("Attack Settings")]
    public bool autoRepeatOnHold = false;

    [Header("Hit Glow Settings")]
    public Material glowMaterial;
    public Color hitGlowColor = Color.white;
    public float hitGlowIntensity = 2f;
    public float hitGlowDuration = 0.15f;

    private PlayerControls playerMovement;
    private SpriteGlowFade hitGlow;
    private bool isRunning;
    private bool isAttacking;
    private bool currentAttackIsPunch;
    private float attackTimeLeft;
    private bool punchHeld;
    private bool kickHeld;
    private bool blockHeld;

    public bool IsAttacking => isAttacking;
    public bool IsBlocking => blockHeld;

    void Awake()
    {
        playerMovement = GetComponent<PlayerControls>();
    }

    void Start()
    {
        EnsureHitGlow();
        ShowPose(idle);
    }

    void Update()
    {
        if (isAttacking)
        {
            // Count down until the current punch or kick is finished.
            attackTimeLeft -= Time.deltaTime;
            if (attackTimeLeft <= 0f)
                FinishAttack();
            return;
        }

        if (blockHeld)
            return;

        bool shouldRun = IsMoving();
        if (shouldRun != isRunning)
        {
            if (shouldRun)
                ShowPose(run, true);
            else
                ShowPose(idle, false);
        }
    }

    void OnDisable()
    {
        isAttacking = false;
        attackTimeLeft = 0f;
        punchHeld = false;
        kickHeld = false;
        blockHeld = false;

        if (playerMovement != null)
        {
            playerMovement.isPunchPressed = false;
            playerMovement.isKickPressed = false;
            playerMovement.isBlockPressed = false;
        }

        if (block != null)
            block.SetActive(false);
    }

    public void OnBlockPressed()
    {
        if (isAttacking)
            return;

        blockHeld = true;
        ShowPose(idle);
        if (block != null)
            block.SetActive(true);
    }

    public void OnBlockReleased()
    {
        if (!blockHeld)
            return;

        blockHeld = false;
        ShowNeutralPose();
    }

    public void OnPunchPressed()
    {
        if (blockHeld || isAttacking)
            return;

        punchHeld = true;
        TriggerPunch();
    }

    public void OnPunchReleased() 
    { 
        punchHeld = false; 
    }

    public void TriggerPunch()
    {
        if (!blockHeld && !isAttacking)
            StartAttack(true);
    }

    public void OnKickPressed()
    {
        if (blockHeld || isAttacking)
            return;

        kickHeld = true;
        TriggerKick();
    }

    public void OnKickReleased() { kickHeld = false; }

    public void TriggerKick()
    {
        if (!blockHeld && !isAttacking)
            StartAttack(false);
    }

    // Start the pose immediately and set how long it should stay visible.
    void StartAttack(bool isPunch)
    {
        isAttacking = true;
        currentAttackIsPunch = isPunch;
        attackTimeLeft = 0.25f;
        if (playerMovement != null)
        {
            if (isPunch) playerMovement.isPunchPressed = true;
            else playerMovement.isKickPressed = true;

            float configuredTime = isPunch ? playerMovement.punchTime : playerMovement.kickTime;
            if (configuredTime > 0f)
                attackTimeLeft = configuredTime;
        }
        ShowPose(isPunch ? punch : kick);
    }

    void FinishAttack()
    {
        if (playerMovement != null)
        {
            if (currentAttackIsPunch) playerMovement.isPunchPressed = false;
            else playerMovement.isKickPressed = false;
        }
        isAttacking = false;
        ShowNeutralPose();

        if (!autoRepeatOnHold)
            return;

        // Repeat the current attack first, or use the other held button.
        if (currentAttackIsPunch && punchHeld) StartAttack(true);
        else if (!currentAttackIsPunch && kickHeld) StartAttack(false);
        else if (punchHeld) StartAttack(true);
        else if (kickHeld) StartAttack(false);
    }

    bool IsMoving()
    {
        return playerMovement != null && Mathf.Abs(playerMovement.horizontal) > 0.01f;
    }

    void ShowNeutralPose()
    {
        bool moving = IsMoving();
        ShowPose(moving ? run : idle, moving);
    }

    // Only the selected pose is visible. Blocking adds the shield separately.
    void ShowPose(GameObject pose, bool running = false)
    {
        if (idle != null) idle.SetActive(pose == idle);
        if (run != null) run.SetActive(pose == run);
        if (punch != null) punch.SetActive(pose == punch);
        if (kick != null) kick.SetActive(pose == kick);
        if (block != null) block.SetActive(false);
        isRunning = running;
    }

    public void PlayHitGlow()
    {
        if (hitGlow == null)
            EnsureHitGlow();
        if (hitGlow != null)
            hitGlow.Play();
    }

    void EnsureHitGlow()
    {
        hitGlow = GetComponent<SpriteGlowFade>();
        if (hitGlow == null)
            hitGlow = gameObject.AddComponent<SpriteGlowFade>();

        if (glowMaterial != null && hitGlow.glowMaterial == null)
            hitGlow.glowMaterial = glowMaterial;
        hitGlow.glowColor = hitGlowColor;
        hitGlow.glowIntensity = hitGlowIntensity;
        hitGlow.fadeDuration = hitGlowDuration;
        hitGlow.enabled = true;
    }
}