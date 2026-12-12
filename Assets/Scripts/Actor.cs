using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public abstract class Actor : MonoBehaviour
{
    
    // TODO: Privatize most of the properties.
    [SerializeField] protected string unitName;
    [SerializeField] protected int health;
    [SerializeField] protected int maxHealth;
    [SerializeField] protected int attack;
    [SerializeField] protected int defense;
    [SerializeField] protected int magicAttack;
    [SerializeField] protected int magicDefense;

    [SerializeField] protected List<string> actions;
    
    [SerializeField] protected Vector3 position;
    [SerializeField] protected Vector2 facingRotation;
    [SerializeField] protected GameObject selectionPointer;
    [SerializeField] protected GameObject aimPointer;
    [SerializeField] protected bool isLeader;

    [SerializeField] protected StatSheet statSheet;
    
    protected IActorAI myAI = null;
    
    protected UnityEvent healthUpdate = new UnityEvent();
    
    #region Setters

    public void SetName(string newName)
    {
        unitName = newName;
    }

    public void SetMaxHealth(int newMaxHealth)
    {
        maxHealth = newMaxHealth;
    }

    public void SetPosition(Vector3 newPosition)
    {
        this.position = newPosition;
    }

    public void SetLeader(bool leader = true)
    {
        isLeader = leader;
    }

    public void SetHealth(int newHealth)
    {
        health = newHealth;
    }
    #endregion
    
    #region Getters
    
    public string GetName() => unitName;
    public int GetHealth() => health;
    public int GetMaxHealth() => maxHealth;
    public Vector3 GetPosition() => position;
    /// <summary>
    /// Returns the player's rotation based on the last rotating input.
    /// </summary>
    /// <remarks>WARNING: This does NOT account for tilemap positions. Diagonals WILL return stuff like 0.71... and so on.
    /// MAKE SURE TO CORRECT THE RETURN VALUE TO PROPER INTEGERS WHEN APPLICABLE.</remarks>
    public Vector2 GetFacingRotation() => facingRotation;
    public bool IsLeader() => isLeader;
    public StatSheet GetStatSheet() => statSheet;
    public int GetAttack() => attack;
    public int GetDefense() => defense;
    public int GetMagicAttack => magicAttack;
    public int GetMagicDefense => magicDefense;
    public List<string> GetActions() => actions;
    
    #endregion
    

    public void InitStats()
    {
        unitName = statSheet.entityName;
        health = statSheet.maxHealth;
        maxHealth = statSheet.maxHealth;
        attack = statSheet.attack;
        defense = statSheet.defense;
        magicAttack = statSheet.magicAttack;
        magicDefense = statSheet.magicDefense;
        actions = new List<string>(statSheet.actions);
    }

    public void InitAI(IActorAI newAI)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        myAI = assembly.CreateInstance((newAI.GetType().ToString())) as IActorAI;
    }

    public void InitAI(string newAIName)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        myAI = assembly.CreateInstance(newAIName) as IActorAI;
    }

    public void Hit(int damage)
    {
        int damageTaken = damage - defense / 2;
        health -= damageTaken;

        if (this is Player && isLeader)
        {
            UIManager.instance.UpdateHealth(health, maxHealth);
        }
        
        // Animation
        UIManager.instance.RequestDamageNumberUI(this.gameObject, -damageTaken);
        healthUpdate.Invoke();

        if (health <= 0)
        {
            foreach (var sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                sprite.enabled = false;
                SetPosition(new Vector3(999f, 999f, 999f));
            }

            if (this is Player && isLeader)
            {
                SceneManager.LoadScene("LoseScreen");
            }
        }
    }

    public void Heal(int healing)
    {
        if (health + healing > maxHealth)
        {
            health = maxHealth;
            if (this is Player && isLeader)
            {
                UIManager.instance.UpdateHealth(health, maxHealth);
            }
            UIManager.instance.RequestDamageNumberUI(this.gameObject, (healing + health) - maxHealth);
        }
        else
        {
            health += healing;
            if (this is Player && isLeader)
            {
                UIManager.instance.UpdateHealth(health, maxHealth);
            }
            UIManager.instance.RequestDamageNumberUI(this.gameObject, healing);
        }
        
    }

    public void Rotate(Vector2 rotDir)
    {
        facingRotation = rotDir;
        
        // TODO: Change sprite to new rotation.
        float angle = Vector2.SignedAngle(Vector2.up, rotDir);
        Vector3 targetRotation = new Vector3(0f, 0f, angle);
        Quaternion euler = Quaternion.Euler(targetRotation);
        aimPointer.transform.rotation = Quaternion.RotateTowards(aimPointer.transform.rotation, euler, 999f);
    }

    public void MoveTick(float timer, float duration, Vector3 destination)
    {
        transform.position = Vector3.Lerp(position, destination, timer / duration);
    }

    public IEnumerator Act()
    {
        Color temp = GetComponentInChildren<SpriteRenderer>().color;
        GetComponentInChildren<SpriteRenderer>().color = Color.white;
        float timer = 0f;
        while (timer < 0.3f)
        {
            yield return null;
            timer += Time.deltaTime;
        }
        GetComponentInChildren<SpriteRenderer>().color = temp;
        
        //Debug.Log($"Actor {unitName} acted.");
    }
}
