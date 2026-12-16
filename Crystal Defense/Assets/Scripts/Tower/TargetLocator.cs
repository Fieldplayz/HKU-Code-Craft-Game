using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetLocator : MonoBehaviour
{
    [SerializeField] private Transform weapon;
    [SerializeField] private ParticleSystem projectileParticles;
    [SerializeField] private float attackRange = 10f;
    private readonly List<EnemyHealth> queuedEnemies = new List<EnemyHealth>();
    private EnemyHealth currentTarget;

    private void OnDisable()
    {
        ClearTrackedEnemies();
    }

    private void Start()
    {
        var _projectileEmission = projectileParticles.emission;
        _projectileEmission.enabled = false;
    }

    private void Update()
    {
        projectileParticles.tag = gameObject.tag;

        SyncQueuedEnemies();

        if (!IsValidTarget(currentTarget))
        {
            currentTarget = GetNextQueuedEnemy();
        }

        if (currentTarget != null)
        {
            AimWeapon(currentTarget);
        }
        else
        {
            Attack(false);
        }
    }

    private void AimWeapon(EnemyHealth target)
    {
        weapon.LookAt(target.gameObject.transform.position);
        Attack(true);
    }

    private void Attack(bool isActive)
    {
        var emissionModule = projectileParticles.emission;
        emissionModule.enabled = isActive;
    }

    private void SyncQueuedEnemies()
    {
        float distanceToTower = 0f;

        // Drop enemies from the queue that died, or walked out of range
        for (int i = queuedEnemies.Count - 1; i >= 0; i--)
        {
            EnemyHealth enemy = queuedEnemies[i];
            if (enemy == null)
            {
                queuedEnemies.RemoveAt(i);
                continue;
            }

            distanceToTower = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToTower > attackRange)
            {
                queuedEnemies.RemoveAt(i);
            }
        }

        // Add any active enemies that have just walked into range
        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyHealth enemy = enemies[i];
            
            if (enemy == null)
            {
                continue;
            }

            distanceToTower = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToTower <= attackRange)
            {
                queuedEnemies.Add(enemy);
                enemy.OnRemoved += HandleEnemyRemoved;
            }
        }
    }

    private EnemyHealth GetNextQueuedEnemy()
    {
        while (queuedEnemies.Count > 0)
        {
            EnemyHealth candidate = queuedEnemies[0];
            queuedEnemies.RemoveAt(0);

            if (IsValidTarget(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private bool IsValidTarget(EnemyHealth enemy)
    {
        if (enemy == null)
        {
            return false;
        }
        float distanceToTower = Vector3.Distance(transform.position, enemy.transform.position);
        return distanceToTower <= attackRange;
    }

    private void RemoveEnemy(EnemyHealth enemy)
    {
        if (!queuedEnemies.Contains(enemy))
        {
            return;
        }

        enemy.OnRemoved -= HandleEnemyRemoved;
        queuedEnemies.Remove(enemy);
    }

    private void HandleEnemyRemoved(EnemyHealth enemy)
    {
        RemoveEnemy(enemy);
    }

    private void ClearTrackedEnemies()
    {
        for (int i = queuedEnemies.Count - 1; i >= 0; i--)
        {
            EnemyHealth enemy = queuedEnemies[i];
            if (enemy != null)
            {
                enemy.OnRemoved -= HandleEnemyRemoved;
            }
        }

        queuedEnemies.Clear();
    }
}