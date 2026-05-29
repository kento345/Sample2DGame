using UnityEngine;
using UnityEngine.InputSystem;
using R3;
using Unity.VisualScripting;               // R3 core
using Cysharp.Threading.Tasks;
using System;              // UniTask
//using R3.Triggers;

public class Player : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float jumpSpeed;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask enemyLayer;

    [SerializeField] CapsuleCollider2D col;
   
    float interval = 2.5f;
    bool isGrounded = false;   
    bool isAttack = false;

    public float MaxLife => 100f;
    public ReactiveProperty<float> life { get; private set; } = new();

    PlayerInput playerInput;
    Rigidbody2D rb;
    Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
                animator = GetComponentInChildren<Animator>();
        life.Value = MaxLife;
        col.enabled = false;
        isAttack = true;
    }

    // Update is called once per frame
    void Update()
    {
        // 移動
        var move = playerInput.actions["Move"].ReadValue<Vector2>();
        if (move.x != 0f)
        {
            rb.linearVelocityX = move.x * speed;

            // 向き
            var localScale = transform.localScale;
            if (move.x < 0)
            {
                localScale.x = 1f;
            }
            else
            {
                localScale.x = -1f;
            }
            transform.localScale = localScale;
        }

        // ジャンプ
        if (playerInput.actions["Jump"].WasPressedThisFrame() && isGrounded)
        {
            animator.Play("Jump");
            rb.linearVelocityY = jumpSpeed;
            isGrounded = false;
        }

        if(playerInput.actions["Attack"].WasPressedThisFrame() && isAttack)
        {
            Attack();
        }
        float mag = rb.linearVelocity.magnitude;

        animator.SetFloat("Speed", mag);
    }

    async void Attack()
    {
        animator.Play("Attack");
        await UniTask.Delay(TimeSpan.FromSeconds(0.2f));
        col.enabled = true;
        isAttack = false;
        if (!isAttack)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
            col.enabled = false;
            await UniTask.Delay(TimeSpan.FromSeconds(2.5f));
            isAttack = true;
        }
    }

    public void Die()
    {
        animator.Play("Die");
        enabled = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & enemyLayer) != 0)
        {
            life.Value -= 10f;
        }
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            // 地面に接触したときの処理
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & enemyLayer) != 0)
        {
            Debug.Log(collision.gameObject.name);
        }
    }
}
