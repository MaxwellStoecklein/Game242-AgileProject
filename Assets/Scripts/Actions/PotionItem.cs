using System.Collections;
using UnityEngine;

public class PotionItem : ItemAction
{
    public override string GetName()
    {
        return "Potion";
    }

    public override IEnumerator ActionCoroutine(Actor myActor)
    {
        /*if (myActor.GetHealth() + 5 > myActor.GetMaxHealth())
        {
            
        }*/
        myActor.Heal(5);
        yield return new WaitForSeconds(0.1f);
    }
}