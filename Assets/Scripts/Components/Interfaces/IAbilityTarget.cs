using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Components.Interfaces
{
    public interface IAbilityTarget : IAbility
    {
        List<GameObject> Targets { get; set; }
    }
}
