using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPreviewManager : MonoBehaviour
{
    public static TowerPreviewManager Instance;

    private GameObject currentPreview;
    private TowerDeckData currentData;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (currentPreview == null) return;

        FollowMouse();
    }

    void FollowMouse()
    {
        Vector3 mouseScreen = Mouse.current.position.ReadValue();

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreen.x, mouseScreen.y, 10f) 
        );

        worldPos.z = 0;

        currentPreview.transform.position = worldPos;
    }

    //gọi khi click slot
    public void StartPreview(TowerDeckData data)
    {
        currentData = data;

        if (currentPreview != null)
        {
            Destroy(currentPreview);
        }

        currentPreview = Instantiate(data.prefab);

        //ghost mode
        SetPreviewVisual(currentPreview);
    }

    private void SetPreviewVisual(GameObject obj)
    {
        foreach (var col in obj.GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        foreach (var sr in obj.GetComponentsInChildren<SpriteRenderer>())
        {
            sr.color = new Color(1, 1, 1, 0.5f);
        }
    }

    public void ConfirmBuild(Vector3 position)
    {
        if (currentData == null) return;
        if (!SummonManager.Instance.CanBuild(currentData.cost))
        {
            Debug.Log("Không đủ điều kiện build!");
            CancelPreview();
            return;
        }

        SummonManager.Instance.Spend(currentData.cost);

        Instantiate(currentData.prefab, position, Quaternion.identity);

        Destroy(currentPreview);
        currentPreview = null;
        currentData = null;
    }
    public void CancelPreview()
    {
        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
            currentData = null;
        }
    }
    public bool IsPreviewing()
    {
        return currentPreview != null;
    }
}