using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Random = Unity.Mathematics.Random;


// X bounds = -9 to 8
// Y bounds = -5 to 4


public class TurnSystem : MonoBehaviour
{
    public static TurnSystem instance;
    
    public InputSystem_Actions actions;
    
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private ExtendedTile doorOne;
    [SerializeField] private ExtendedTile doorTwo;
    public BoundsInt bounds;
    private List<Vector3Int> doors = new List<Vector3Int>();
    
    public GameObject playerPrefab;
    public GameObject enemyPrefab;
    public GameObject potionPrefab;
    
    private List<Actor> actors = new();
    private List<Enemy> enemies = new();
    private Dictionary<GameObject, Vector3Int> groundItems = new();
    
    private Dictionary<Actor, MoveAction> moveQueue = new();
    private Dictionary<Actor, IEntityAction> actionQueue = new();
    private List<ItemAction> inventory = new List<ItemAction>();
    public int invSize { get => inventory.Count; }
    
    private int currentActorTurn = -1;
    private Actor currentActor;

    private bool listenInputs = false;
    public bool manualMode = true;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Decide Unit turns

        InitTurnOrderState();
        actions = new InputSystem_Actions();
        actions.Enable();
        ControlManager.instance.InitTurnSystem(this);
    }

    void InitTurnOrderState()
    {
        /*for (int i = 0; i < 10; i++)
        {
            if (i == 0)
            {
                AddActor(playerPrefab);
                actors[i].SetLeader();
                continue;
            }
            
            if (actors.FindAll(FindPlayer).Count < 1)
            {
                if (RngManager.instance.SpawnRandom.NextInt(0, 2) == 0)
                {
                    AddActor(playerPrefab);
                }
                else
                { 
                    AddActor(enemyPrefab);
                }
            }
            else
            {
                AddActor(enemyPrefab);
                actors[i].InitAI("RoamerAI");
            }
        }*/

        #region AITests

        ForceSpawnActor(playerPrefab);
        actors[0].transform.position = new Vector3(-1, -6f);
        actors[0].SetPosition(actors[0].transform.position);
        actors[0].SetLeader();
        actors[0].InitStats();
        
        // Hostile
        ForceSpawnActor(enemyPrefab);
        actors[1].InitAI("HostileAI");
        actors[1].transform.position = new Vector3(-2f, 5f);
        actors[1].SetPosition(actors[1].transform.position);
        enemies.Add(actors[1] as Enemy);
        ForceSpawnActor(enemyPrefab);
        actors[2].InitAI("HostileAI");
        actors[2].transform.position = new Vector3(0f, 5f);
        actors[2].SetPosition(actors[2].transform.position);
        enemies.Add(actors[2] as Enemy);
        // Roamer
        ForceSpawnActor(enemyPrefab);
        actors[3].InitAI("RoamerAI");
        actors[3].transform.position = new Vector3(-8f, 7f);
        actors[3].SetPosition(actors[3].transform.position);
        enemies.Add(actors[3] as Enemy);
        // Dummy
        /*ForceSpawnActor(enemyPrefab);
        actors[4].InitAI("DummyAI");
        actors[4].transform.position = new Vector3(-1f, 8f);
        actors[4].SetPosition(actors[4].transform.position);
        ForceSpawnActor(enemyPrefab);
        actors[5].InitAI("DummyAI");
        actors[5].transform.position = new Vector3(1f, 8f);
        actors[5].SetPosition(actors[5].transform.position);*/

        #endregion

        int xIncrement = 0;
        int yIncrement = 0;

        int loopSizeX = Mathf.Abs(bounds.x - bounds.size.x);
        int loopSizeY = Mathf.Abs(bounds.y - bounds.size.y);
        
        if (bounds.x > bounds.size.x)
            xIncrement = -1;
        else xIncrement = 1;
        if (bounds.y > bounds.size.y)
            yIncrement = -1;
        else yIncrement = 1;
        
        int a = bounds.x;
        int b = bounds.y;

        Debug.Log($"Loop Size: {loopSizeX}x {loopSizeY}y\n" +
                  $"Bounds: {a}x {b}y\n" +
                  $"Increments: {xIncrement}x {yIncrement}y");
        for (int i = 0; i < loopSizeX; i++)
        {
            for (int j = 0; j < loopSizeY; j++)
            {
                ExtendedTile tile = tilemap.GetTile(new Vector3Int(a, b, 0)) as ExtendedTile;
                /*if (tile != null)
                    Debug.Log($"Found tile {tile.tileType} at {a}x, {b}y");
                else
                    Debug.Log($"Invalid tile at {a}x, {b}y");*/
                if (tile != null &&
                    tile.tileType == ExtendedTile.TileType.Stairs)
                {
                    doors.Add(new Vector3Int(a, b, 0));
                }
                b += yIncrement;
            }
            a += xIncrement;
            b = bounds.y;
        }

        Debug.Log($"Doors: {doors.Count}");
        
        AddItem(potionPrefab, new Vector3Int(-2, -2, 0));
        AddItem(potionPrefab, new Vector3Int(4, -2, 0));
        
        /*inventory.Add(new PotionItem());
        inventory.Add(new PotionItem());
        inventory.Add(new PotionItem());*/
        
        NextTurn();
    }
    
    void AddActor(GameObject actor)
    {
        Actor temp;
        actors.Add(temp = Instantiate(actor).GetComponent<Actor>());
        temp.SetName((actors.Count).ToString());
        temp.SetMaxHealth(10);

        foreach (Actor entity in actors)
        {
            Vector3Int newPos = new Vector3Int(RngManager.instance.SpawnRandom.NextInt(-9, 9), 
                RngManager.instance.SpawnRandom.NextInt(-5, 5), 0);
            while (FindMatchingPosition(newPos))
            {
                newPos.x = RngManager.instance.SpawnRandom.NextInt(-9, 9);
                newPos.y = RngManager.instance.SpawnRandom.NextInt(-5, 5);
            }

            entity.SetPosition(new Vector3Int(newPos.x, newPos.y, 0));
            entity.transform.position = new Vector3(newPos.x, newPos.y, 0);
            entity.InitStats();
            entity.Rotate(Vector2.down);
        }
            
            

        bool FindMatchingPosition(Vector3Int pos)
        {
            foreach (Actor obj in actors)
            {
                if (Mathf.Approximately(obj.transform.position.x, pos.x) && Mathf.Approximately(obj.transform.position.y, pos.y))
                {
                    return true;
                }
            }
            return false;
        }
    }

    void AddItem(GameObject item, Vector3Int pos)
    {
        GameObject tempItem = Instantiate(item);
        tempItem.transform.position = pos;
        groundItems.Add(tempItem, pos);
    }

    void ForceSpawnActor(GameObject actor)
    {
        Actor temp;
        actors.Add(temp = Instantiate(actor).GetComponent<Actor>());
        temp.SetName((actors.Count).ToString());
        temp.SetMaxHealth(10);
        temp.InitStats();
        temp.Rotate(Vector2.down);
    }

    private bool FindPlayer(Actor actor)
    {
        return actor is Player;
    }

    void NextTurn()
    {
        int deadCount = 0;
        foreach (Enemy enemy in enemies)
        {
            if (enemy.GetHealth() <= 0)
            {
                deadCount++;
            }
        }

        if (enemies.Count <= 0 || deadCount >= enemies.Count)
        {
            foreach (var door in doors)
            {
                tilemap.SetTile(door, doorOne);
            }
            Debug.Log("Opened doors");
        }
        
        // Player or enemy turn?
        currentActorTurn = (currentActorTurn + 1) % actors.Count;
        currentActor = actors[currentActorTurn];
        Debug.Log($"Turn {currentActor.GetName()} started.\n" + $"Actor is {currentActor.GetType().ToString()}");

        if (currentActor is Player)
        {
            //Debug.Log("Starting player turn.");
            if (manualMode)
            {
                if (tilemap.GetTile<ExtendedTile>(tilemap.WorldToCell(currentActor.GetPosition())).tileType ==
                    ExtendedTile.TileType.Stairs && (deadCount >= enemies.Count || enemies.Count <= 0))
                {
                    SceneManager.LoadScene("WinScreen");
                }
                
                StartPlayerTurn();
            }
            else if (currentActor.IsLeader())
            {
                UIManager.instance.UpdateHealth(currentActor.GetHealth(), currentActor.GetMaxHealth());
                if (tilemap.GetTile<ExtendedTile>(tilemap.WorldToCell(currentActor.GetPosition())).tileType ==
                    ExtendedTile.TileType.Stairs && (deadCount >= enemies.Count || enemies.Count <= 0))
                {
                    SceneManager.LoadScene("WinScreen");
                }
                
                StartPlayerTurn();
            }
            else
            {
                StartPlayerAITurn();
            }
        }
        else if (currentActor.GetHealth() > 0)
        {
            //Debug.Log("Starting enemy turn.");
            StartEnemyTurn();
        }
        else
        {
            moveQueue.Remove(currentActor);
            actionQueue.Remove(currentActor);
            MoveAction stall = new MoveAction();
            stall.destination = currentActor.transform.position;
            //moveQueue.Add(currentActor, stall);
            StartCoroutine(ExecuteAction(stall));
            //NextTurn();
        }
    }

    void StartPlayerAITurn()
    {
        //Actor.Action playerAIAction = ((Player)currentActor).ChooseAction();
        IEntityAction playerAIAction = ((Player)currentActor).ChooseAction();
        StartCoroutine(ExecuteAction(playerAIAction));
    }
    
    void StartPlayerTurn()
    {
        UIManager.instance.UpdateHealth(currentActor.GetHealth(), currentActor.GetMaxHealth());
        
        // On turn start checks (e.g DoTs, )
        Vector3Int playerPosInt = new Vector3Int(Mathf.RoundToInt(currentActor.GetPosition().x), 
            Mathf.RoundToInt(currentActor.GetPosition().y),
            0);
        foreach (var groundItem in groundItems)
        {
            if (playerPosInt == groundItem.Value)
            {
                inventory.Add(new PotionItem());
                groundItems.Remove(groundItem.Key);
                Destroy(groundItem.Key);
                break;
            }
        }
        
        // set actionable to true (UI and controls scripts check this to see if they should listen to player)
        
        // focus camera on player
        
        // await input response
        //listenInputs = true;
        ControlManager.instance.SetToMoveMode();
        //Debug.Log("Set listen inputs to true");
    }

    void StartEnemyTurn()
    {
        Debug.Log("Starting enemy turn");
        //Actor.Action enemyAction = ((Enemy)currentActor).ChooseAction();
        IEntityAction enemyAction = ((Enemy)currentActor).ChooseAction();
        StartCoroutine(ExecuteAction(enemyAction));
    }

    IEnumerator ExecuteAction(IEntityAction action)
    {
        // TODO: Add if action is moveaction
        Debug.Log($"Got {action.GetType().Name} from {currentActor.GetName()}");
        if (action is MoveAction)
        {
            Debug.Log($"Actor {currentActor.GetName()} moved.");
            moveQueue.Add(currentActor, (MoveAction)action);
        }
        else if (action is SkillAction || action is ItemAction)
        {
            if (currentActor is Player)
            {
                //yield return StartCoroutine(PlayerActCoroutine());
                yield return StartCoroutine(action.ActionCoroutine(currentActor));
                Debug.Log($"Actor {currentActor.GetName()} executed act! They're a player so they skipped queue.");
                
                /*if (moveQueue.Count > 0)
                {
                    yield return StartCoroutine(MoveQueueCoroutine());
                }
                else
                {
                    Debug.Log("Action queue was empty, so it was skipped.");
                }

                if (actionQueue.Count > 0)
                {
                    yield return StartCoroutine(ActQueueCoroutine());
                    Debug.Log("This should print after act queue exec.");
                }*/
            }
            else
            {
                Debug.Log($"Actor {currentActor.GetName()} acted. They're an enemy so their act was held.");
                actionQueue.Add(currentActor, action);
            }
        }

        if (/*currentActor is Player || */actors[(currentActorTurn + 1) % actors.Count] is Player)
        {
            Debug.Log("Next turn is player.");
            if (manualMode || actors[(currentActorTurn + 1) % actors.Count].IsLeader())
            {
                Debug.Log("Manual Mode is on or next player is the leader");
                yield return StartCoroutine(ActQueueCoroutine());

                yield return StartCoroutine(MoveQueueCoroutine());
            }
            else if (!manualMode)
            {
                yield return StartCoroutine(ActQueueCoroutine());
                /*foreach (var queuedActor in actionQueue)
                {
                    Debug.Log($"Actor {queuedActor.Key.GetName()} executed act!");
                    yield return StartCoroutine(queuedActor.Value.ActionCoroutine(queuedActor.Key)); // TODO: Change to some kinda ai act coro
                }*/
            }
        }
        
        NextTurn();
    }
    
    /*IEnumerator ExecuteAction(Actor.Action action)
    {
        if (action.actionType == Actor.Action.ActionType.Move)
        {
            Debug.Log($"Actor {currentActor.GetName()} moved.");
            moveQueue.Add(currentActor, action);
        }
        else if (action.actionType == Actor.Action.ActionType.Act)
        {
            if (currentActor is Player)
            {
                yield return StartCoroutine(MoveQueueCoroutine());
                yield return StartCoroutine(ActQueueCoroutine());
                Debug.Log($"Actor {currentActor.GetName()} executed act! They're a player so they skipped queue.");
                yield return StartCoroutine(PlayerActCoroutine());
            }
            else
            {
                Debug.Log($"Actor {currentActor.GetName()} acted. They're an enemy so their act was held.");
                actionQueue.Add(currentActor, action);
            }
        }

        if (actors[(currentActorTurn + 1) % actors.Count] is Player)
        {
            if (manualMode || actors[(currentActorTurn + 1) % actors.Count].IsLeader())
            {
                yield return StartCoroutine(MoveQueueCoroutine());

                yield return StartCoroutine(ActQueueCoroutine());
            }
            /*else if (!manualMode)
            {
                foreach (var queuedActor in actionQueue)
                {
                    Debug.Log($"Actor {queuedActor.Key.GetName()} executed act!");
                    yield return StartCoroutine(queuedActor.Key.Act()); // TODO: Change to some kinda ai act coro
                }
            }#1#
        }
        
        NextTurn();
    }*/

    IEnumerator ActQueueCoroutine()
    {
        Debug.Log("Action queue started");
        foreach (var queuedActor in actionQueue)
        {
            Debug.Log($"Actor {queuedActor.Key.GetName()} executed act!");
            yield return StartCoroutine(queuedActor.Value.ActionCoroutine(queuedActor.Key)); // TODO: Change to some kinda ai act coro
        }
        Debug.Log("Action queue ended");
        actionQueue.Clear();
    }
    
    IEnumerator MoveQueueCoroutine()
    {
        float timer = 0f;
        float gameSpeed = 0.5f; // TODO: When creating config system, make this configurable

        foreach (var queuedActor in moveQueue)
        {
            //Debug.Log($"RotateDir: {queuedActor.Value.destination - queuedActor.Key.GetPosition()}");
            queuedActor.Key.Rotate(queuedActor.Value.destination - queuedActor.Key.GetPosition());
        }
        
        while (timer < gameSpeed)
        {
            foreach (var queuedActor in moveQueue)
            {
                queuedActor.Key.MoveTick(timer, gameSpeed, queuedActor.Value.destination);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        foreach (var queuedActor in moveQueue)
        {
            Debug.Log($"Actor {queuedActor.Key.GetName()} executed move!");
            
            queuedActor.Key.SetPosition(queuedActor.Value.destination);
        }
        moveQueue.Clear();
    }

    public void PlayerMove(Vector3Int direction)
    {
        //Actor.Action playerAction = new Actor.Action();
        MoveAction playerAction = new MoveAction();
        playerAction.destination = GridManager.instance.StageMap.CellToWorld(
            new Vector3Int((int)math.round(currentActor.GetPosition().x),
                (int)math.round(currentActor.GetPosition().y)) +
            direction);
        
        StartCoroutine(ExecuteAction(playerAction));
    }

    IEnumerator PlayerActCoroutine()
    {
        yield return currentActor.Act();
    }

    public void RequestPlayerMove(Vector2 dir)
    {
        Vector3Int dirInt = new Vector3Int(0, 0, 0);

        if (dir.x > 0)
            dirInt.x = 1;
        else if (dir.x < 0)
            dirInt.x = -1;
        if (dir.y > 0)
            dirInt.y = 1;
        else if (dir.y < 0)
            dirInt.y = -1;
        
        MoveAction temp = new MoveAction();
        temp.destination = GridManager.instance.StageMap.CellToWorld(
            new Vector3Int((int)math.round(currentActor.GetPosition().x),
                (int)math.round(currentActor.GetPosition().y)) +
            dirInt);
        
        if (CheckWalkableTile(currentActor, temp) && CheckVacantTile(temp))
        {
            PlayerMove(new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y)));
            ControlManager.instance.SetToAwaitMode();
        }
    }
    
    public void RequestPlayerRotate(Vector2 dir)
    {
        currentActor.Rotate(dir);
    }

    public void RequestPlayerStandardAttack()
    {
        FlashSkill flashAction = new FlashSkill();
        StartCoroutine(ExecuteAction(flashAction));
    }

    public void RequestPlayerAction(IEntityAction action)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        IEntityAction savedAction = assembly.CreateInstance(action.GetType().Name) as IEntityAction;
        // TODO: Verify what is causing issues here. Occasional NullRefExecp and entity stays white or halts movement halfway through.
        // Note: unsure this is even the cause now.
        StartCoroutine(ExecuteAction(action));
    }

    public bool CheckVacantTile(MoveAction moveAction)
    {
        // Currently just checks if a tile is either occupied or will be occupied.
        /* TODO: Allow movement on an occupied tile if we know the tile will empty before our turn in the queue.
                 e.g: An entity is on that tile, but decided to move elsewhere (and their movement is confirmed to be valid.
                 What can go wrong:
                    - The entity we expect to leave the tile is stopped from moving by an action, debuff, etc.
                    - 
        */
        
        
        bool vacant = true;
        
        foreach (var actor in actors)
        {
            //Debug.Log($"Comparing pos {tilemap.WorldToCell(actor.GetPosition())} to {moveAction.destination}");
            if (tilemap.WorldToCell(actor.GetPosition()) == moveAction.destination)
            {
                //Debug.Log($"{actor.name}'s destination is NOT VACANT");
                vacant = false;
            }
        }

        if (vacant)
        {
            foreach (var queuedTile in moveQueue)
            {
                if (tilemap.WorldToCell(queuedTile.Value.destination) == moveAction.destination)
                {
                    vacant = false;
                }
            }
        }
        
        return vacant;
    }

    public Actor GetActorAtTile(Vector3Int position)
    {
        foreach (var actor in actors)
        {
            if (tilemap.WorldToCell(actor.GetPosition()) == position)
            {
                return actor;
            }
        }

        return null;
    }

    public bool CheckWalkableTile(Actor actor, MoveAction moveAction)
    {
        bool walkable = true;

        ExtendedTile tile = tilemap.GetTile(tilemap.WorldToCell(moveAction.destination)) as ExtendedTile;
        
        if (tile != null)
        {
            if (tile.tileType == ExtendedTile.TileType.Wall)
            {
                walkable = false;
            }
        }

        return walkable;
    }

    public Actor GetCurrentActor()
    {
        return currentActor;
    }

    public List<ItemAction> GetInventory()
    {
        return inventory;
    }

    public Tilemap GetTilemap()
    {
        return tilemap;
    }
    // Update is called once per frame
    void Update()
    {
        /*if (listenInputs)
        {
            /*if (actions.Player.Move.ReadValue<Vector2>().magnitude > 0.1)
            {
                
            }#1#
            
            if (actions.Player.Move.inProgress)
            {
                listenInputs = false;

                Vector2 dir = actions.Player.Move.ReadValue<Vector2>();
                
                PlayerMove(new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y)));
            }

            if (actions.Player.Attack.triggered)
            {
                listenInputs = false;
                
                StartCoroutine(PlayerActCoroutine());
            }
        }*/
    }
}
