using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : NewMonoBehaviour
{
    [SerializeField] private LayerMask SetupslotLayer;
    private void Update()
    {
         this.BtnSlot();
    }
 
    private void BtnSlot()
    {
        if (!TowerPreviewManager.Instance.IsPreviewing()) return;

        Vector3 mouseScreen = Mouse.current.position.ReadValue();

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreen.x, mouseScreen.y, 10f)
        );

        worldPos.z = 0;

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero, Mathf.Infinity, SetupslotLayer);
        SlotManager.Instance.ResetHover();

        if (hit.collider != null)
        {
            Slot slot = hit.collider.GetComponent<Slot>();

            if (slot != null)
            {
                slot.Hover(); 
            }
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (hit.collider != null)
            {
                TowerPreviewManager.Instance.ConfirmBuild(hit.transform.position);
            }
            else
            {
                TowerPreviewManager.Instance.CancelPreview();
            }
            SlotManager.Instance.HideAll();
        }
    }
}

