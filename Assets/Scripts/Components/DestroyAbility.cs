using Assets.Scripts.Components.Interfaces;
using System;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.Components
{
    internal class DestroyAbility : MonoBehaviour, IConvertGameObjectToEntity //, IAbility
    {
        public bool shouldBeDestroyed = false;

        public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
        {
            dstManager.AddComponentData(entity, new DestroyData());
        }

        //public void Execute()
        //{
        //    if (this.gameObject == null)

        //}
    }

    public struct DestroyData : IComponentData
    {
        //public bool isDestroyed;
    }


}
