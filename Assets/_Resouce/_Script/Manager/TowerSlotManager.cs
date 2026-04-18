using System.Collections.Generic;
using UnityEngine;

public class TowerSlotManager : NewMonoBehaviour
{
    public static TowerSlotManager Instance;

    [SerializeField] private List<TowerSlot> towerSlots = new();
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    } 
    public void Register(TowerSlot slot)
    {
        if (!towerSlots.Contains(slot))
            towerSlots.Add(slot);
    }

    public void RefreshAll()
    {
        foreach (var slot in towerSlots)
        {
            slot.RefreshState();
        }
    }
}