using UnityEngine;
public interface IActorAI
{
    public IEntityAction GetAction(Transform myTransform, Actor self);
}