
using UnityEngine;
using UnityEngine.UI;

public class Player_Health : MonoBehaviour
{
    public float maxhealth = 100f;
    public float currenthealth;

    public Slider healthBar;

    private bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;

        currenthealth = maxhealth;

        healthBar.maxValue = maxhealth;
        healthBar.value = currenthealth;

        Debug.Log("Player Health: " + currenthealth);
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currenthealth -= damage;

        currenthealth = Mathf.Clamp(
            currenthealth, 0f, maxhealth
        );

        healthBar.value = currenthealth;

        Debug.Log("Player Health: " + currenthealth);

        if (currenthealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log("GAME OVER");

        Time.timeScale = 0f;
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        currenthealth += amount;

        currenthealth = Mathf.Clamp(
            currenthealth, 0f, maxhealth
        );

        healthBar.value = currenthealth;

        Debug.Log("Player Health: " + currenthealth);
    }
}