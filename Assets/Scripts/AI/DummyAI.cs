using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Lobotomized actor AI only capable of skipping its turn by moving to its current tile.
/// </summary>
public class DummyAI : IActorAI
{
    public IEntityAction GetAction(Transform myTransform, Actor self)
    {
        MoveAction moveAction = new MoveAction();
        moveAction.destination = GridManager.instance.StageMap.CellToWorld(
            new Vector3Int((int)math.round(myTransform.position.x), (int)math.round(myTransform.position.y)));
        return moveAction;
    }
}