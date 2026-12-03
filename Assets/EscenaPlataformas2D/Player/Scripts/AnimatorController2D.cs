using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatorController2D : MonoBehaviour
{
    //Component references
    Rigidbody2D rb;
    Animator animator;
    GroundCheck2D groundCheck;
    InputAction move;

    //Control
    //Variables
    [SerializeField]
    float runThreshold = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        groundCheck = GetComponentInChildren<GroundCheck2D>();
        move = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame


    void Update()
    {
        Vector2 v = rb.linearVelocity;

        // Cambiar el parámetro Velocity del Animator según la velocidad del jugador
        if (Mathf.Abs(v.x) > runThreshold) animator.SetFloat("VelocityX", 2.1f);         //Correr
        else animator.SetFloat("VelocityX", 0f); //IDLE

        if (Mathf.Abs(v.y) > 0.1f) animator.SetFloat("VelocityY", v.y); 
        else animator.SetFloat("VelocityY", 0f);

        if (move.ReadValue<Vector2>().y > 0.1f)
        {
            animator.SetBool("LookUp", true);
            animator.SetBool("LookDown", false);
        }
        else if (move.ReadValue<Vector2>().y < -0.1f)
        {
            animator.SetBool("LookUp", false);
            animator.SetBool("LookDown", true);
        }
        else
        {
            animator.SetBool("LookUp", false);
            animator.SetBool("LookDown", false);
        }


        animator.SetBool("IsGrounded", groundCheck.IsGrounded());
    }

    public void TriggerHurt()
    {
        animator.SetTrigger("Hurt");
    }

    public void TriggerVictory()
    {
        animator.SetTrigger("Victory");
    }
}
