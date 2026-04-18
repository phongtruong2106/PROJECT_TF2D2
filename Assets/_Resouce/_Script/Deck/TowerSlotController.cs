using System.Collections.Generic;
using UnityEngine;

public class TowerSlotController : NewMonoBehaviour
{
    [SerializeField] private List<TowerSlot> slots = new();
    [SerializeField] private TowerDeckData[] towerDatas;
    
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
    private  void SetupSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (i >= towerDatas.Length) break;

            slots[i].SetTowerData(towerDatas[i]);
        }
    }
}