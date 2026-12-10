using UnityEngine;
using UnityEngine.Events;

public class TimeAdd : MonoBehaviour
{
    [SerializeField] float timeToAdd = 10f;
    [SerializeField] UnityEvent OnTimeAdd;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TimeManager.Instance.AddTime(timeToAdd);
            OnTimeAdd.Invoke();
            gameObject.SetActive(false);
        }
    }
}
