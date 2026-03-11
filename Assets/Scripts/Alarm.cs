using System;
using UnityEngine;

public class Alarm : MonoBehaviour
{
    public event Action<Collider> AlarmActivated;
    public event Action<Collider> AlarmDeactivated;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
        AlarmActivated?.Invoke(other);
    }

    private void OnTriggerExit(Collider other)
    {
        AlarmDeactivated?.Invoke(other);
    }
}
