using System;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{

    //Prevents repeated hits
    private bool alreadyHit = false;

    [SerializeField] private AudioClip[] damageSoundClips;

    private void OnEnable()
    {
        alreadyHit = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (alreadyHit)
        {
            return;
        }

        // Find the player who owns the collider that was hit
        PlayerHealth target = other.GetComponentInParent<PlayerHealth>();

        //prevent multiple hits
        if (target == null)
        {
            return;
        }           

        // Check which player this hitbox belongs to
        GameObject attacker = transform.root.gameObject;

        // Prevent hitting oneself
        if (target.gameObject == attacker)
        {
            return;
        }   

        if (attacker.name.StartsWith("Mahesh"))
        {
            SoundFXManager.instance.PlayRandomSoundFXClip(damageSoundClips, transform, 1f);
            Debug.Log("Mahesh hit Pawan");
        }
        else if (attacker.name.StartsWith("Pawan"))
        {
            SoundFXManager.instance.PlayRandomSoundFXClip(damageSoundClips, transform, 1f);
            Debug.Log("Pawan hit Mahesh");
        }

        target.TakeHit();

        alreadyHit = true;
    }
}
