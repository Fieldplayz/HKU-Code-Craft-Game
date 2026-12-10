using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetLocator : MonoBehaviour
{
    [SerializeField] private Transform weapon;
    [SerializeField] private ParticleSystem projectileParticles;
    private List<Enemy> trackedEnemies = new List<Enemy>();

    // Update is called once per frame
    private void Update()
    {
        projectileParticles.tag = gameObject.tag;

        if (trackedEnemies.Count > 0)
        {
            AimWeapon();
        }
        else
        {
            var _projectileEmission = projectileParticles.emission;
            _projectileEmission.enabled = false;
        }
        
    }

  

    private void AimWeapon()
    {
        if (trackedEnemies[0] == null)
        {
            trackedEnemies.RemoveAt(0);
            Attack(false);
            return;
        }

        weapon.LookAt(trackedEnemies[0].transform);
        Attack(true);

    }

    private void Attack(bool isActive)
    {
        var _emissionModule = projectileParticles.emission;
        _emissionModule.enabled = isActive;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<Enemy>(out Enemy _enemy))
        {
            if (!trackedEnemies.Contains(_enemy))
            {
                trackedEnemies.Add(_enemy);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.TryGetComponent<Enemy>(out Enemy _enemy))
        {
            if (trackedEnemies.Contains(_enemy))
            {
                trackedEnemies.Remove(_enemy);
            }
        }
    }
}
