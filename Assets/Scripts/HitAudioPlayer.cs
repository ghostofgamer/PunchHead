using UnityEngine;

public class HitAudioPlayer : MonoBehaviour
{
    [Header("Настройки звука удара")] 
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] hitSounds;
    [SerializeField] private AudioClip[] painSounds;

    [Header("Параметры случайности")] 
    [SerializeField] private float minPitch = 0.95f;
    [SerializeField] private float maxPitch = 1.05f;
    [SerializeField] private float minVolume = 0.7f;
    [SerializeField] private float maxVolume = 1f;

    private AudioClip _currentClip;
    private float _volume;

    public void PlayHitSound()
    {
        PlayRandomClip(hitSounds);
    }

    public void PlayPainSound()
    {
        PlayRandomClip(painSounds);
    }

    private void PlayRandomClip(AudioClip[] clips)
    {
        if (audioSource == null || clips == null || clips.Length == 0)
            return;

        _currentClip = clips[Random.Range(0, clips.Length)];
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        _volume = Random.Range(minVolume, maxVolume);
        audioSource.PlayOneShot(_currentClip, _volume);
    }
}