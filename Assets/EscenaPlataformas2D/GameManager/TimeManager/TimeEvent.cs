using UnityEngine;
using UnityEngine.Events;

public class TimeEvent : MonoBehaviour
{
    [SerializeField] float threshold = 10f;   // ← segundos
    [SerializeField] UnityEvent OnTimeReached;
    bool triggered = false;

    void Update()
    {
        if (!triggered && TimeManager.Instance.timeLeft <= threshold)
        {
            triggered = true;                 // ← no se vuelve a armar
            OnTimeReached.Invoke();
        }
    }

}
