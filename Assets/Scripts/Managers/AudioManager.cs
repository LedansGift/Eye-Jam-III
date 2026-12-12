using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AudioManager : MonoBehaviour
{
    private const float MIN_PITCH_VARIATION = 0.8f;
    private const float MAX_PITCH_VARIATION = 1.2f;
    private const float FADE_SPEED = 0.25f;

    private static int sfxPoolCounter = 0;
    private float fadeCounter = 0f;

    private float localMusicVolume = 1f;

    private bool fadeIn = false;
    private bool fadeOut = false;

    [SerializeField]
    private AudioSource musicAudioSource;

    [SerializeField]
    private ChangeMusicSO defaultTrack;

    [SerializeField]
    private AudioSource[] localSfxPool;
    private static AudioSource[] sfxPool;
    private static EventHandler<ChangeMusicSO> OnNewMusicTrack;

    private void OnEnable()
    {
        PauseManager.OnMusicVolumeUpdated += UpdateMusicVolume;
        OnNewMusicTrack += ChangeMusicEvent;

        sfxPool = localSfxPool;
        sfxPoolCounter = 0;
    }

    private void OnDisable()
    {
        OnNewMusicTrack -= ChangeMusicEvent;
        PauseManager.OnMusicVolumeUpdated -= UpdateMusicVolume;

        StopAllCoroutines();
    }

    void Start()
    {
        ChangeMusicTrack(defaultTrack.newMusicTrack, defaultTrack.trackVolume);
    }

    private void Update()
    {
        if (fadeIn)
        {
            FadeIn();
        }
        else if (fadeOut)
        {
            FadeOut();
        }
    }

    private void SetMusicAudioSourceVolume(float newVolume)
    {
        fadeIn = false;
        fadeOut = false;

        musicAudioSource.volume = newVolume * localMusicVolume;
    }

    private void FadeIn()
    {
        fadeCounter += FADE_SPEED * Time.unscaledDeltaTime;

        if (fadeCounter < 1f)
        {
            float volume = Mathf.Lerp(
                0f,
                PlayerOptions.GetMusicVolume() * localMusicVolume,
                fadeCounter
            );
            musicAudioSource.volume = volume;
        }
        else
        {
            musicAudioSource.volume = PlayerOptions.GetMusicVolume();

            fadeIn = false;
        }
    }

    private void FadeOut()
    {
        fadeCounter += FADE_SPEED * 1.5f * Time.unscaledDeltaTime;

        if (fadeCounter < 1f)
        {
            float volume = Mathf.Lerp(
                PlayerOptions.GetMusicVolume() * localMusicVolume,
                0f,
                fadeCounter
            );
            musicAudioSource.volume = volume;
        }
        else
        {
            fadeOut = false;
        }
    }

    private void FadeOutMusic()
    {
        fadeOut = true;
        fadeIn = false;
        fadeCounter = 0f;
    }

    private void FadeInMusic()
    {
        musicAudioSource.Play();
        SetMusicAudioSourceVolume(0f);
        fadeIn = true;
        fadeOut = false;
        fadeCounter = 0f;
    }

    public void StartMusic()
    {
        FadeInMusic();
    }

    public void ChangeMusicTrack(AudioClip newMusic, float musicVolume = 1f)
    {
        if (!musicAudioSource.clip)
        {
            musicAudioSource.clip = newMusic;
            localMusicVolume = musicVolume;
            FadeInMusic();

            return;
        }

        FadeOutMusic();

        StartCoroutine(MusicChangeDelay(newMusic, musicVolume));
    }

    private IEnumerator MusicChangeDelay(AudioClip newMusic, float musicVolume)
    {
        yield return new WaitForSeconds(1f);

        musicAudioSource.clip = newMusic;
        localMusicVolume = musicVolume;
        FadeInMusic();
    }

    public void StopMusic()
    {
        //FadeOutMusic();
        musicAudioSource.Stop();
    }

    private static AudioSource PlaySFXClip(
        AudioClip clip,
        Vector3 position,
        float volume,
        float pitch
    )
    {
        AudioSource source = sfxPool[sfxPoolCounter];
        source.transform.position = position;
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;

        source.Play();

        sfxPoolCounter++;

        if (sfxPoolCounter >= sfxPool.Length)
        {
            sfxPoolCounter = 0;
        }

        return source;
    }

    public static AudioSource PlaySFX(SFXObject sFX, Vector3 originPosition, bool varyPitch = true)
    {
        if (!Application.isPlaying)
        {
            return null;
        }

        float pitchVariance = 1f;

        if (varyPitch)
        {
            pitchVariance = Random.Range(MIN_PITCH_VARIATION, MAX_PITCH_VARIATION);
        }

        return PlaySFXClip(
            sFX.sfxClip,
            originPosition,
            sFX.volume * PlayerOptions.GetSFXVolume(),
            sFX.pitch * pitchVariance
        );
    }

    private void ChangeMusicEvent(object sender, ChangeMusicSO musicSO)
    {
        ChangeMusicTrack(musicSO.newMusicTrack, musicSO.trackVolume);
    }

    public static void SetNewMusicTrack(ChangeMusicSO musicSO)
    {
        OnNewMusicTrack?.Invoke(null, musicSO);
    }

    private void UpdateMusicVolume(object sender, float newVolume)
    {
        SetMusicAudioSourceVolume(PlayerOptions.GetMusicVolume());
    }
}
