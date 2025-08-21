using Assets.Scripts.Components;
using Unity.Entities;
using UnityEngine;

public class EntityDestroySystem : ComponentSystem
{
    private EntityQuery destroyQuery;

    protected override void OnCreate()
    {
        destroyQuery = GetEntityQuery(ComponentType.ReadOnly<DestroyData>(), ComponentType.ReadOnly<Transform>());
    }

    protected override void OnUpdate()
    {
        var dstManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        Entities.With(destroyQuery).ForEach((Entity entity, Transform transform) =>
        {
            GameObject gameObject = transform.gameObject;
            if (gameObject != null)
            {
                DestroyAbility destroyAbility = gameObject.GetComponent<DestroyAbility>();
                if (destroyAbility != null && destroyAbility.shouldBeDestroyed)
                {
                    dstManager.DestroyEntity(entity);
                    GameObject.Destroy(gameObject);
                }
            }
        });

    }
}
