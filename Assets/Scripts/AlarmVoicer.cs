using System.Collections;
using UnityEngine;

public class AlarmVoicer : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _maximumVolumeValue = 1f;
    [SerializeField] private float _minimumVolumeValue = 0f;
    [SerializeField] private float _volumeChangeRate = 1f;

    private Coroutine _changeAlarmVolume;

    public void StartAlarm()
    {
        StopExistingAlarmVolumeChange();

        _audioSource.Play();

        StartAlarmVolumeChange(_maximumVolumeValue);
    }

    public void StopAlarm()
    {
        StopExistingAlarmVolumeChange();

        StartAlarmVolumeChange(_minimumVolumeValue);
    }

    private IEnumerator ChangeAlarmVolumeTo(float targetValue)
    {
        while (_audioSource.volume != targetValue)
        {
            _audioSource.volume =
                Mathf.MoveTowards(_audioSource.volume, targetValue, Time.deltaTime * _volumeChangeRate);

            yield return null;
        }

        if (_audioSource.volume == 0)
        {
            _audioSource.Stop();
        }
    }

    private void StopExistingAlarmVolumeChange()
    {
        if (_changeAlarmVolume != null)
        {
            StopCoroutine(_changeAlarmVolume);
        }
    }

    private void StartAlarmVolumeChange(float targetValue)
    {
        _changeAlarmVolume = StartCoroutine(ChangeAlarmVolumeTo(targetValue));
    }
}