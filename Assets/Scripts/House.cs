using UnityEngine;

public class House : MonoBehaviour
{
    [SerializeField] private Room _room;
    [SerializeField] private AlarmVoicer _alarmVoicer;
    
    private void OnEnable()
    {
        _room.Entered += OnRoomEntered;
        _room.Exited += OnRoomExited;
    }

    private void OnDisable()
    {
        _room.Entered -= OnRoomEntered;
        _room.Exited -= OnRoomExited;
    }

    private void OnRoomEntered()
    {
        _alarmVoicer.StartAlarm();
    }

    private void OnRoomExited()
    {
        _alarmVoicer.StopAlarm();
    }
}
