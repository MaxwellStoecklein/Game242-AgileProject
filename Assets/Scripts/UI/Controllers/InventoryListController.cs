using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryListController : MonoBehaviour
{
    bool started = false;
    int readyCount = 0;
    
    List<DiscreetButtonControl> elements = new List<DiscreetButtonControl>(); // TODO: Turn into dict with <Ctrl, Action> pair

    private void OnEnable()
    {
        Debug.Log("InventoryListController OnEnable");

        if (!started)
        {
            elements.AddRange(gameObject.GetComponentsInChildren<DiscreetButtonControl>());
            started = true;
        }

        Debug.Log("Started bool true");
        // Get current character's list of actions

        foreach (DiscreetButtonControl ctrl in elements)
        {
            InitializeElement(ctrl);
        }
        
        List<ItemAction> currentItems = TurnSystem.instance.GetInventory();
        int index = 0;

        foreach (ItemAction item in currentItems)
        {
            if (index < elements.Count)
            {
                elements[index].actionName = item.GetType().ToString();
                elements[index].ParseAction();
                index++;
            }
        }
        
        for (; index < elements.Count; index++)
        {
            elements[index].GetComponentInChildren<TMP_Text>().text = "---";
            elements[index].actionName = string.Empty;
            elements[index].ParseAction();
        }
    }
    
    public void ChildReady()
    {
        readyCount++;
    }
    
    void InitializeElement(DiscreetButtonControl element) // TODO: Add Action as input param
    {
        element.gameObject.GetComponentInChildren<TMP_Text>().text = "ItemName";
    }
    
    public int GetMyIndex(DiscreetButtonControl element)
    {
        for (int i = 0; i < elements.Count; i++)
        {
            if (elements[i] == element)
                return i;
        }
        return -1;
    }
}