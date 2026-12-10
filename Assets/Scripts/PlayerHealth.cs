using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public Slider healthBar;
    public Image fillImage;                  // the Slider's Fill object
    public Color fullColor = Color.green;
    public Color lowColor = Color.red;
    public GameObject gameOverPanel;

    [Header("Enemy contact")]
    public float enemyDamage = 5f;
    public float enemyDamageCooldown = 0.5f; // 5 / 0.5s = 10 damage per second
    public float touchPadding = 0.1f;

    [Header("Fall damage")]
    public float minFallSpeed = 12f;         // landing speed with no damage
    public float damagePerSpeed = 5f;
    public bool debugLogs = false;

    float currentHealth;
    bool isDead;
    float lastEnemyHitTime = -999f;

    CharacterController cc;
    bool wasGrounded = true;
    float peakFallSpeed;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
        if (fillImage != null) fillImage.color = fullColor;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (isDead) return;
        CheckFall();
        CheckEnemyContact();
    }

    void CheckFall()
    {
        bool grounded = cc.isGrounded;

        if (!grounded)
            peakFallSpeed = Mathf.Max(peakFallSpeed, -cc.velocity.y);

        if (grounded && !wasGrounded)
        {
            if (debugLogs) Debug.Log("Landing speed: " + peakFallSpeed);
            if (peakFallSpeed > minFallSpeed)
                TakeDamage((peakFallSpeed - minFallSpeed) * damagePerSpeed);
            peakFallSpeed = 0f;
        }
        if (grounded) peakFallSpeed = 0f;

        wasGrounded = grounded;
    }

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
                if (Time.time - lastEnemyHitTime < enemyDamageCooldown) return;
                lastEnemyHitTime = Time.time;
                TakeDamage(enemyDamage);
                return;
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);

        if (healthBar != null) healthBar.value = currentHealth;
        if (fillImage != null)
        {
            fillImage.color = Color.Lerp(lowColor, fullColor, currentHealth / maxHealth);
            fillImage.enabled = currentHealth > 0f;
        }
        if (currentHealth <= 0f) Die();
    }

    void Die()
    {
        isDead = true;
        if (gameOverPanel) gameOverPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}