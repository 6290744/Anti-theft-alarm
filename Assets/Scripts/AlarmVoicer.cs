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
        if (_changeAlarmVolume != null)
        {
            StopCoroutine(_changeAlarmVolume);
        }

        _audioSource.Play();

        _changeAlarmVolume = StartCoroutine(ChangeAlarmVolumeTo(_maximumVolumeValue));
    }

    public void StopAlarm()
    {
        if (_changeAlarmVolume != null)
        {
            StopCoroutine(_changeAlarmVolume);
        }

        _changeAlarmVolume = StartCoroutine(ChangeAlarmVolumeTo(_minimumVolumeValue));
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
}