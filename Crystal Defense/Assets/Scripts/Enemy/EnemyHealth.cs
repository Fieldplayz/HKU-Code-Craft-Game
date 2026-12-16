using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using System.Runtime.CompilerServices;

[RequireComponent(typeof(Enemy))]
public class EnemyHealth : MonoBehaviour, IDamageable, IKill
{
    public event Action<EnemyHealth> OnRemoved;

    [SerializeField] float health = 100;
    [Tooltip("Adds amount to max Hit Points when enemy dies")]
    [SerializeField] int difficultyRamp = 1;
    [SerializeField] private HealthBar healthBar;
    

    private float currentHealth = 0;
    private bool isRemoved;
    private Enemy enemy;
    private EnemyStatus enemyStatus;

    void OnEnable()
    {
        currentHealth = health;

        healthBar.UpdateHealthBar(health, currentHealth);
    }

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        enemyStatus = GetComponent<EnemyStatus>();
    }

    private void OnParticleCollision(GameObject other)
    {
        Projectile hitProjectile = other.GetComponent<Projectile>();
        float _statusEffectChance = UnityEngine.Random.Range(0, 1.1f); 

        Damage(hitProjectile.ProjectileDamage);
        
        if (_statusEffectChance <= hitProjectile.StatusEffect.StatusEffectChance && !enemyStatus.GetActiveStatus())
        {
            enemyStatus.SetStatusEffect(hitProjectile.StatusEffect);
        }
    }

    

    public void Damage(float damage)
    {
        currentHealth = currentHealth - damage;
        healthBar.UpdateHealthBar(health, currentHealth);

        if (currentHealth <= 0)
        {
            NotifyAndCleanup();
            Kill();
        }
    }

    public void SetHealth(float health)
    {
        currentHealth = health;
    }

    public void Kill()
    {
        enemy.RewardGold();
        Destroy(gameObject);
    }

    public void NotifyAndCleanup()
    {
        if (isRemoved)
        {
            return;
        }

        isRemoved = true;
        OnRemoved?.Invoke(this);
    }
}
