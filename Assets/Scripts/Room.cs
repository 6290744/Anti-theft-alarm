using System;
using UnityEngine;

public class Room : MonoBehaviour
{
    public event Action Entered;
    public event Action Exited;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Thief _))
        {
            Entered?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Thief _))
        {
            Exited?.Invoke();
        }
    }
}
