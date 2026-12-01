using System.Collections;

public abstract class ItemAction : IEntityAction
{
    public virtual string GetName()
    {
        return GetType().Name;
    }

    public abstract IEnumerator ActionCoroutine(Actor myActor);
}