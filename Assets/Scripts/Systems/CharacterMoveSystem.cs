using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

internal class CharacterMoveSystem : ComponentSystem
{
    private EntityQuery moveQuery;

    protected override void OnCreate()
    {
        moveQuery = GetEntityQuery(ComponentType.ReadOnly<InputData>(), ComponentType.ReadOnly<MoveData>(), ComponentType.ReadOnly<Transform>());
    }

    protected override void OnUpdate()
    {
        Entities.With(moveQuery).ForEach(
            (Entity entity, Transform transform, ref InputData inputData, ref MoveData move) =>
            {
                Vector3 pos = transform.position;
                bool dash = inputData.Dash != 0;
                if (dash)
                    move.SpeedMultiplier = 2f;
                else
                    move.SpeedMultiplier = 1f;
                Vector3 positionChange = new Vector3(inputData.Move.x * move.Speed * move.SpeedMultiplier, 0, inputData.Move.y * move.Speed * move.SpeedMultiplier);
                pos += positionChange;
                transform.position = pos;
                Animator animator = transform.gameObject.GetComponent<Animator>();
                if (positionChange.magnitude > 0)
                {
                    transform.rotation = Quaternion.Euler(0, 90 - math.atan2(positionChange.z, positionChange.x) / math.PI * 180, 0);
                    if (animator != null)
                        animator.SetInteger("MoveState", dash ? 2 : 1);
                }
                else
                {
                    if (animator != null)
                        animator.SetInteger("MoveState", 0);
                }
            }
            );
    }
}
