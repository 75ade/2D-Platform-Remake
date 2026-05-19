using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Coin Pick Up SFX")]
    [SerializeField] private AudioClip coinPickUpClip;
    [SerializeField] [Range(0, 1)] private float coinPickUpVolume = 1f;

    [Header("Arrow Shoot SFX")]
    [SerializeField] private AudioClip attackClip;
    [SerializeField] [Range(0, 1)] private float attackVolume = 1f;

    [Header("Arrow Hit Enemy SFX")]
    [SerializeField] private AudioClip arrowHitEnemySFX;
    [SerializeField] [Range(0, 1)] private float arrowHitEnemyVolume = 1f;

    [Header("Arrow Hit Platform SFX")]
    [SerializeField] private AudioClip arrowHitPlatformSFX;
    [SerializeField] [Range(0, 1)] private float arrowHitPlatformVolume = 1f;

    [Header("Health Regeneration SFX")]
    [SerializeField] private AudioClip healthRegenSFX;
    [SerializeField] [Range(0, 1)] private float healthRegenVolume = 1f;

    // [Header("Run SFX")]
    // [SerializeField] private AudioClip runSFX;
    // [SerializeField] [Range(0, 1)] private float runVolume = 1f;

    // [Header("Jump SFX")]
    // [SerializeField] private AudioClip jumpSFX;
    // [SerializeField] [Range(0, 1)] private float jumpVolume = 1f;


    private void PlayClip(AudioClip clip, float volume, Transform transform = null)
    {
        if (transform == null)   AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        else AudioSource.PlayClipAtPoint(clip, transform.position, volume);
    }

    public void PlayCoinPickUpSFX()
    {
        PlayClip(coinPickUpClip, coinPickUpVolume);
    }

    public void PlayAttackSFX()
    {
        PlayClip(attackClip, attackVolume);
    }

    public void PlayArrowHitEnemySFX(Transform arrowTransform)
    {
        PlayClip(arrowHitEnemySFX, arrowHitEnemyVolume, arrowTransform);
    }

    public void PlayArrowHitPlatformSFX(Transform arrowTransform)
    {
        PlayClip(arrowHitPlatformSFX, arrowHitPlatformVolume, arrowTransform);
    }

    public void PlayHealthRegenSFX()
    {
        PlayClip(healthRegenSFX, healthRegenVolume);
    }

    // public void PlayRunSFX()
    // {
    //     PlayClip(runSFX, runVolume, null);
    // }

    // public void PlayJumpSFX()
    // {
    //     PlayClip(jumpSFX, jumpVolume, null);
    // }
}
