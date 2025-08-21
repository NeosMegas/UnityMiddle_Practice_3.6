using Unity.Entities;
using UnityEngine;

internal class BulletDataConverter : MonoBehaviour, IConvertGameObjectToEntity
{
    public float speed;
    public Vector3 moveDirection;
    public float damage;
    public float lifeTime;

    public void Convert(Entity entity, EntityManager dstManager, GameObjectConversionSystem conversionSystem)
    {
        dstManager.AddComponentData(entity, new BulletData()
        {
            Damage = damage,
            LifeTime = lifeTime,
            MoveDirection = moveDirection
        });
        dstManager.AddComponentData(entity, new MoveData()
            {
                Speed = speed / 100,
                SpeedMultiplier = 1
            });
    }
}

public struct BulletData : IComponentData
{
    public float Damage;
    public float LifeTime;
    public float CurrentLifeTime;
    public Vector3 MoveDirection;
}