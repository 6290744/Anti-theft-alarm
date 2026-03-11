using System.Collections;
using UnityEngine;

public class AlarmVoicer : MonoBehaviour
{
    [SerializeField]  private Alarm _alarm;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private float _maximumVolumeValue = 1f;
    [SerializeField] private float _minimumVolumeValue = 0f;
    [SerializeField] private float _volumeChangeRate = 1f;

    private void OnEnable()
    {
        _alarm.AlarmActivated += StartAlarmSoundEffect;
        _alarm.AlarmDeactivated += StopAlarmSoundEffect;
    }

    private void OnDisable()
    {
        _alarm.AlarmActivated -= StartAlarmSoundEffect;
        _alarm.AlarmDeactivated -= StopAlarmSoundEffect;
    }

    private void StartAlarmSoundEffect(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out Thief _))
        {
            _audioSource.Play();
            
            StartCoroutine(ChangeAlarmVolumeTo(_maximumVolumeValue));
        }
    }

    private void StopAlarmSoundEffect(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out Thief _))
        {
            StartCoroutine(ChangeAlarmVolumeTo(_minimumVolumeValue));
        }
    }

    private IEnumerator ChangeAlarmVolumeTo(float targetValue)
    {
        while (_audioSource.volume != targetValue)
        {
            _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, targetValue, Time.deltaTime * _volumeChangeRate);
            
            yield return null;
        }
    }
}
