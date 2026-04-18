using System.Collections.Generic;
using UnityEngine;

public class TowerSlotController : NewMonoBehaviour
{
    [SerializeField] private List<TowerSlot> slots = new();
    [SerializeField] private List<TowerDeckData> towerDatas = new();
    
    protected override void Awake()
    {
        base.Awake();
        this.LoadSlots();
        SetupSlots();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlots();
        SetupSlots();
    }

    private void LoadSlots()
    {
        slots.Clear();

        foreach (Transform child in transform)
        {
            TowerSlot slot = child.GetComponent<TowerSlot>();

            if (slot != null)
            {
                slots.Add(slot);
            }
        }

        Debug.Log("Loaded slots: " + slots.Count);

    }
    public List<TowerSlot> GetSlots()
    {
        return slots;
    }
    private void SetupSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (i < towerDatas.Count)
            {
                slots[i].SetTowerData(towerDatas[i]);
            }
            else
            {
                slots[i].SetTowerData(null); // clear slot
            }
        }
    }
    public void AddTower(TowerDeckData data)
    {
        if (towerDatas.Contains(data)) return;

        if (towerDatas.Count >= slots.Count)
        {
            Debug.Log("Full slot");
            return;
        }

        towerDatas.Add(data);
        SetupSlots();
    }

    public void RemoveTower(TowerDeckData data)
    {
        if (!towerDatas.Contains(data)) return;

        towerDatas.Remove(data);
        SetupSlots();
    }
}