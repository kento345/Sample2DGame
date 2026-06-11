using R3;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] LayerMask weaponLayer;
    [SerializeField] float moveSpeed = 2f;
    public GameObject player;
    private float knockbackTime = 0.3f;
    private float knockbackCounter;
    private Vector3 knockbackDir;
    bool isKnckback = false;
    bool isHit = false;
    public float MaxLife => 100f;
    public ReactiveProperty<float> life { get; private set; } = new();

    public Spwan spwan;
    Rigidbody2D rb;
    Sencer sencer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        life.Value = MaxLife;
        rb = GetComponent<Rigidbody2D>();
        sencer = GetComponentInChildren<Sencer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isKnckback)
        {
            float direction = player.transform.position.x - transform.position.x;
            rb.linearVelocity = new Vector2(direction * moveSpeed * Time.deltaTime, rb.linearVelocity.y);
        }
        if (isKnckback)
        {
            knockbackCounter -= Time.deltaTime;
            if (knockbackCounter <= 0)
            {
                isKnckback = false;
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
    private void FixedUpdate()
    {
        if (isKnckback)
        {
            rb.linearVelocity = knockbackDir;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & weaponLayer) != 0)
        {
            isHit = false;
            isKnckback = true;
            knockbackCounter = knockbackTime;
            knockbackDir = -rb.linearVelocity.normalized * 5f;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & weaponLayer) != 0 && !isHit)
        {
            life.Value -= 20f;
            isHit = true;
        }
    }

    void OnDestroy()
    {
        if(spwan != null)
        {
            spwan.EnemyDestoryed();
        }
    }
}

