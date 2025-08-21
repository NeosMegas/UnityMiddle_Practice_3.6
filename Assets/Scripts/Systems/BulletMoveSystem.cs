using Unity.Entities;
using UnityEngine;

internal class BulletMoveSystem : ComponentSystem
{
    private EntityQuery moveQuery;

    protected override void OnCreate()
    {
        moveQuery = GetEntityQuery(ComponentType.ReadOnly<MoveData>(), ComponentType.ReadOnly<BulletData>(), ComponentType.ReadOnly<Transform>());
    }

    protected override void OnUpdate()
    {
        Entities.With(moveQuery).ForEach(
            (Transform transform, ref MoveData move) =>
            {
                ref var bulletTransform = ref transform;
                bulletTransform.position += bulletTransform.forward * move.Speed * Time.DeltaTime;
            }
            );
    }
}
