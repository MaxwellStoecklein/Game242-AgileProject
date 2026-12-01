using Unity.Mathematics;
using UnityEngine;

public class HostileAI : IActorAI
{
    public IEntityAction GetAction(Transform myTransform, Actor self)
    {
        for (int i = -1; i < 2; i++)
        {
            for (int j = -1; j < 2; j++)
            {
                Actor temp = TurnSystem.instance.GetActorAtTile(
                    new Vector3Int((int)self.GetPosition().x + i, (int)self.GetPosition().y + j, 0));
                if (temp != null && temp != self && temp is Player)
                {
                    CutSkill attack = new CutSkill();
                    self.Rotate(new Vector2(i, j));
                    return attack;
                }
            }
        }
        
        MoveAction moveAction = new MoveAction();
        moveAction.destination = GridManager.instance.StageMap.CellToWorld(
            new Vector3Int((int)math.round(myTransform.position.x), (int)math.round(myTransform.position.y)));
        return moveAction;
    }
}