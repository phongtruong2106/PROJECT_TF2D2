using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPreviewManager : MonoBehaviour
{
    public static TowerPreviewManager Instance;
    private TowerRangeVisual previewRange;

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

    private void FollowMouse()
    {
        Vector3 mouseScreen = Mouse.current.position.ReadValue();

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreen.x, mouseScreen.y, 10f) 
        );

        worldPos.z = 0;

        currentPreview.transform.position = worldPos;
    }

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
        previewRange = currentPreview.GetComponent<TowerRangeVisual>();
        if (previewRange != null)
        {
            previewRange.SetRange(data.range);
            previewRange.Show();
        }
        var tower = currentPreview.GetComponent<Tower>();
        if (tower != null)
        {
            tower.SetPreview(true);
        }
    }

    private void SetPreviewVisual(GameObject obj)
    {
        foreach (var col in obj.GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

    
    }

    public void ConfirmBuild(Vector3 position)
    {
         if (currentData == null) return;
        if (!SummonManager.Instance.CanBuild(currentData.cost))
        {
            CancelPreview();
            return;
        }

        SummonManager.Instance.Spend(currentData.cost);

        GameObject tower = Instantiate(currentData.prefab, position, Quaternion.identity);

        TowerRangeVisual range = tower.GetComponentInChildren<TowerRangeVisual>();
        if (range != null)
        {
            range.Hide();
        }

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
            previewRange = null;
        }
    }
    public bool IsPreviewing()
    {
        return currentPreview != null;
    }
}