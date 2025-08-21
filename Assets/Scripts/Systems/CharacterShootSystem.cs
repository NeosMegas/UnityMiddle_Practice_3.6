using Assets.Scripts.Components.Interfaces;
using Unity.Entities;

internal class CharacterShootSystem : ComponentSystem
{
    private EntityQuery shootQuery;

    protected override void OnCreate()
    {
        shootQuery = GetEntityQuery(ComponentType.ReadOnly<InputData>(), ComponentType.ReadOnly<ShootData>(), ComponentType.ReadOnly<UserInputData>());
    }

    protected override void OnUpdate()
    {
        Entities.With(shootQuery).ForEach(
            (Entity entity, UserInputData inputData, ref InputData input) =>
            {
                if (input.Shoot > 0f && inputData.shootAction != null && inputData.shootAction is IAbility ability)
                {
                    ability.Execute();
                }
            }
            );
    }
}
