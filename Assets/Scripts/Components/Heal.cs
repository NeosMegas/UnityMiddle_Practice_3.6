using Assets.Scripts.Components;
using Assets.Scripts.Components.Interfaces;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour, IAbilityTarget
{
    public int Health = 10;
    public List<GameObject> Targets { get; set; }
    public bool isUsed = false;

    public void Execute()
    {
        GameObject someoneToHeal = null;
        foreach (var target in Targets)
        {
            if (target.CompareTag("Player"))
            {
                someoneToHeal = target;
                break;
            }
        }
        var health = someoneToHeal?.GetComponent<CharacterHealth>();
        if (health != null && !isUsed)
        {
            health.Health += Health;
            isUsed = true;
            DestroyAbility destroyAbility = GetComponent<DestroyAbility>();
            if (destroyAbility != null)
                destroyAbility.shouldBeDestroyed = true;
        }
    }
}
