using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : MonoBehaviour
{
    public AudioSource AudioSourceCrush;
    public float TimeEffect = .3f;

    public static bool IsSoundEnabled { get; private set; }
    private bool _isPlaySound;

    public void Init()
    {
        _isPlaySound = false;
        AudioSourceCrush.volume = 0;

        if (GameData.IsSoundEnabled)
            OnSound();
        else
            OffSound();
    }

    public void OffSound()
    {
        AudioSourceCrush.Stop();
        IsSoundEnabled = false;
    }

    public void OnSound()
    {
        AudioSourceCrush.Play();
        AudioSourceCrush.volume = 0;
        IsSoundEnabled = true;
    }

    public void StartCrush()
    {
        if (_isPlaySound)
            return;

        _isPlaySound = true;

        StopAllCoroutines();
        StartCoroutine(ChangeVolume(AudioSourceCrush.volume,1));
    }

    public void StopCrush()
    {
        if (!_isPlaySound)
            return;

        _isPlaySound = false;

        StopAllCoroutines();
        StartCoroutine(ChangeVolume(AudioSourceCrush.volume,0));
    }

    private IEnumerator ChangeVolume(float startVolume, float targetVolume)
    {
        float t = 0;
        while (t < TimeEffect)
        {
            t += Time.deltaTime;
            AudioSourceCrush.volume = Mathf.Lerp(startVolume, targetVolume, t / TimeEffect);

            yield return null;
        }
        AudioSourceCrush.volume = targetVolume;
    }

}
