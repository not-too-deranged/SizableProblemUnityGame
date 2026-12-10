using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public Slider healthBar;
    public GameObject gameOverPanel;

    [Header("Enemy")]
    public float enemyDamage = 10f;
    public float enemyDamageCooldown = 1f;
    public float touchPadding = 0.1f; 

    [Header("Fall damage")]
    public float minFallSpeed = 20f;      
    public float damagePerSpeed = 5f;   

    float currentHealth;
    bool isDead;
    float lastEnemyHitTime = -999f;

    CharacterController cc;
    Rigidbody rb;
    float lastYVelocity;
    bool wasGrounded;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();

        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;
        if (cc != null)
        {
            CheckFallCharacterController();
            CheckEnemyContact();
        }
    }

   
    void CheckFallCharacterController()
    {
        bool grounded = cc.isGrounded;
        if (grounded && !wasGrounded)
        {
            float impact = -lastYVelocity;
            ApplyFallDamage(impact);
        }
        wasGrounded = grounded;
        lastYVelocity = cc.velocity.y;
    }

    void FixedUpdate()
    {
        if (rb != null) lastYVelocity = rb.linearVelocity.y; 
    }

    void ApplyFallDamage(float impactSpeed)
    {
        //Debug.Log("Landing speed: " + impactSpeed);
        if (impactSpeed > minFallSpeed)
            TakeDamage((impactSpeed - minFallSpeed) * damagePerSpeed);
    }

   
    /*void OnCollisionEnter(Collision c)
    {
        if (rb != null)
            ApplyFallDamage(-lastYVelocity); 
        HandleEnemy(c.gameObject);
    }

    void OnCollisionStay(Collision c) => HandleEnemy(c.gameObject);
    void OnTriggerEnter(Collider other) => HandleEnemy(other.gameObject);
    void OnTriggerStay(Collider other) => HandleEnemy(other.gameObject); */

   
    void OnControllerColliderHit(ControllerColliderHit hit) => HandleEnemy(hit.gameObject);

    void CheckEnemyContact()
    {
        float radius = cc.radius + touchPadding;
        Vector3 center = transform.TransformPoint(cc.center);
        float half = Mathf.Max(cc.height / 2f - cc.radius, 0f);
        Vector3 p1 = center + Vector3.up * half;
        Vector3 p2 = center - Vector3.up * half;

        Collider[] hits = Physics.OverlapCapsule(p1, p2, radius, ~0, QueryTriggerInteraction.Collide);
        foreach (var h in hits)
        {
            if (h.CompareTag("Enemy") || h.transform.root.CompareTag("Enemy"))
            {
                HandleEnemy(h.gameObject);
                break;
            }
        }
    }

    void HandleEnemy(GameObject go)
    {
        if (isDead) return;
        if (!go.CompareTag("Enemy") && !go.transform.root.CompareTag("Enemy")) return;
        if (Time.time - lastEnemyHitTime < enemyDamageCooldown) return;
        lastEnemyHitTime = Time.time;
        TakeDamage(enemyDamage);
    }

    public void TakeDamage(float amount)
    {
        //Debug.Log($"TakeDamage {amount}\n{System.Environment.StackTrace}");
        if (isDead) return;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        healthBar.value = currentHealth;
        if (currentHealth <= 0f) Die();
    }

    void Die()
    {
        isDead = true;
        if (gameOverPanel) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // freeze the game
    }



    
}