using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class CollisionSystem : ComponentSystem
{
    private EntityQuery collisionQuery;
    private Collider[] results = new Collider[50];

    protected override void OnCreate()
    {
        collisionQuery = GetEntityQuery(ComponentType.ReadOnly<ActorColliderData>(), ComponentType.ReadOnly<Transform>());
    }

    protected override void OnUpdate()
    {
        var dstManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        
        Entities.With(collisionQuery).ForEach((Entity entity, CollisionAbility collisionAbility, ref ActorColliderData colliderData) => {
            var gameObject = collisionAbility.gameObject;
            float3 position = gameObject.transform.position;
            Quaternion rotation = gameObject.transform.rotation;

            collisionAbility.Collisions?.Clear();

            int size = 0;
            switch (colliderData.ColliderType)
            {
                case ColliderType.Sphere:
                    size = Physics.OverlapSphereNonAlloc(colliderData.SphereCenter + position, colliderData.SphereRadius, results);
                    break;
                case ColliderType.Capsule:
                    var point1 = colliderData.CapsuleStart + position;
                    var point2 = colliderData.CapsuleEnd + position;
                    var center = (point1 + point2) / 2f;
                    point1 = (float3)(rotation * (point1 - center)) + center;
                    point2 = (float3)(rotation * (point2 - center)) + center;
                    size = Physics.OverlapCapsuleNonAlloc(point1, point2, colliderData.CapsuleRadius, results);
                    break;
                case ColliderType.Box:
                    size = Physics.OverlapBoxNonAlloc(colliderData.BoxCenter + position, colliderData.BoxHalfExtents, results);
                    break;
            }
            if (size > 0)
            {
                foreach (Collider result in results)
                {
                    collisionAbility?.Collisions?.Add(result);
                }
                collisionAbility.Execute();
            }
        });
    }
}
