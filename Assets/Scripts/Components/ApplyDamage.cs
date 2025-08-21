using Assets.Scripts.Components.Interfaces;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplyDamage : MonoBehaviour, IAbilityTarget
{
    public int Damage = 10;
    public float damageInterval = 1f;
    public List<GameObject> Targets { get; set ; }
    private float damageTimer = 0f;

    public void Execute()
    {
        if (damageTimer >= damageInterval)
        {
            foreach (var target in Targets)
            {
                var health = target.GetComponent<CharacterHealth>();
                if (health != null)
                    health.Health -= Damage;
            }
            damageTimer = 0f;
        }
        else
            damageTimer += Time.deltaTime;
    }
}
