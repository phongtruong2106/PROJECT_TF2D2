using System.Collections.Generic;
using UnityEngine;

public class SlotManager : NewMonoBehaviour
{
    public static SlotManager Instance;
    [SerializeField] private List<Slot> slots = new List<Slot>();  
    
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }
    public void Register(Slot slot)
    {
        if (!slots.Contains(slot))
            slots.Add(slot);
    }

    public void ShowAll()
    {
        foreach (var slot in slots)
            slot.Show();
    }

    public void HideAll()
    {
        foreach (var slot in slots)
            slot.Hide();
    }

    public void ResetHover()
    {
        foreach (var slot in slots)
            slot.UnHover();
    }

}