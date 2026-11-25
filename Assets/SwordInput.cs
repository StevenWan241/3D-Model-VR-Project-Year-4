using UnityEngine;
using UnityEngine.InputSystem;

public class SwordInput : MonoBehaviour
{
    [SerializeField] float idleDelay = 10f;
    Animator anim;
    SwordHolder holder;
    float idleTimer;

    void Awake()
    {
        anim = GetComponent<Animator>();
        holder = GetComponent<SwordHolder>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var mouse = Mouse.current;

        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        { holder.SwordToHand(); anim.SetTrigger("Slash"); idleTimer = 0f; }
        if (mouse != null && mouse.rightButton.wasPressedThisFrame)
        { holder.SwordToHand(); anim.SetTrigger("Defend"); idleTimer = 0f; }

        bool inIdleAction = anim.GetCurrentAnimatorStateInfo(0).IsName("IdleSheathe");
        bool moving = anim.GetFloat("Speed") > 0.1f || !anim.GetBool("Grounded");

        if (moving)
        {
            holder.SwordToHand();
            idleTimer = 0f;
            anim.ResetTrigger("IdleAction");
            return;
        }
        if (inIdleAction || holder.IsSheathed) { idleTimer = 0f; return; }

        idleTimer += Time.deltaTime;
        if (idleTimer >= idleDelay)
        {
            anim.SetTrigger("IdleAction");
            idleTimer = 0f;
        }
    }
}
