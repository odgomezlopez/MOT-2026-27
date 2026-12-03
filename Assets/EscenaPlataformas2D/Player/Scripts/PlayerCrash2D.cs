using UnityEngine;
using UnityEngine.Events;

public class PlayerCrash2D : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float fallLimit = -10f;   // más abajo: ha caído

    [SerializeField] UnityEvent OnCrash;
    [SerializeField] UnityEvent OnFall;
    bool hasFallen = false;

    AnimatorController2D animatorController;

    private void Start()
    {
        animatorController = GetComponent<AnimatorController2D>();
    }

    void Update()
    {
        if (transform.position.y < fallLimit && !hasFallen)
        {
            PlataformGameManager.Instance.GameOver();
            OnFall.Invoke();
            animatorController.TriggerHurt();
            hasFallen = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstaculo"))
        {
            OnCrash.Invoke();
            animatorController.TriggerHurt();
            PlataformGameManager.Instance.GameOver();
        }
    }
}
