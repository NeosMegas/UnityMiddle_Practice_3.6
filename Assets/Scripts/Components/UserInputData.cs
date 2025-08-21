using Assets.Scripts.Components.Interfaces;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

internal class UserInputData : MonoBehaviour, IConvertGameObjectToEntity
{
    public float speed;
    public MonoBehaviour shootAction;

    public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
    {
        dstManager.AddComponentData(entity, new InputData());
        dstManager.AddComponentData(entity, new MoveData()
            {
                Speed = speed / 100,
                SpeedMultiplier = 1
            });
        if (shootAction != null && shootAction is IAbility)
            dstManager.AddComponentData(entity, new ShootData());
    }
}

public struct InputData : IComponentData
{
    public float2 Move;
    public float Shoot;
    public float Dash;
}

public struct MoveData : IComponentData
{
    public float Speed;
    public float SpeedMultiplier;
}

public struct ShootData : IComponentData
{

}