using UnityEngine;

public class HeroKnight : MonoBehaviour
{
    [SerializeField] float m_speed = 4.0f;
    private Animator m_animator;
    private Rigidbody2D m_body2d;
    private SpriteRenderer m_spriteRenderer;

    void Start()
    {
        m_animator = GetComponent<Animator>();
        m_body2d = GetComponent<Rigidbody2D>();
        m_spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Get A and D key input (Horizontal axis)
        float inputX = Input.GetAxisRaw("Horizontal");

        // Flip sprite left or right when moving
        if (inputX > 0)
            m_spriteRenderer.flipX = false;
        else if (inputX < 0)
            m_spriteRenderer.flipX = true;

        // Move left and right while keeping existing vertical velocity (gravity)
        m_body2d.linearVelocity = new Vector2(inputX * m_speed, m_body2d.linearVelocity.y);

        // Switch animation: 1 when running, 0 when idle
        if (Mathf.Abs(inputX) > Mathf.Epsilon)
        {
            m_animator.SetInteger("AnimState", 1);
        }
        else
        {
            m_animator.SetInteger("AnimState", 0);
        }
    }
}