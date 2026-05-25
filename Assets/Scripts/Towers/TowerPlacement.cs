using UnityEngine;
using System.Collections.Generic;

public class TowerPlacement : MonoBehaviour
{
    private GameObject currentPreview;
    private GameObject towerPrefabToBuild;
    private bool isPlacing = false;
    private SpriteRenderer previewRenderer;

    private List<Vector3> occupiedPositions = new List<Vector3>();
    private float placementGridSize = 0.5f;

    public void StartPlacingTower(GameObject towerPrefab)
    {
        if (towerPrefab == null) return;
        if (GameManager.Instance.IsGameOver()) return;

        towerPrefabToBuild = towerPrefab;
        isPlacing = true;

        currentPreview = Instantiate(towerPrefab);
        previewRenderer = currentPreview.GetComponent<SpriteRenderer>();
        if (previewRenderer == null) previewRenderer = currentPreview.AddComponent<SpriteRenderer>();

        foreach (Component comp in currentPreview.GetComponents<Component>())
        {
            if (!(comp is Transform) && !(comp is SpriteRenderer))
            {
                if (comp is Collider2D) ((Collider2D)comp).enabled = false;
                else if (comp is Behaviour) ((Behaviour)comp).enabled = false;
            }
        }

        Debug.Log("🎯 Started placing tower");
    }

    private void Update()
    {
        if (!isPlacing || currentPreview == null) return;

        UpdatePreviewPosition();
        ValidatePlacement();

        if (Input.GetMouseButtonDown(0))
        {
            PlaceTower();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CancelPlacement();
        }
    }

    private void UpdatePreviewPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        worldPos.z = 0f;
        currentPreview.transform.position = worldPos;
    }

    private void ValidatePlacement()
    {
        if (previewRenderer == null) return;

        bool canPlace = true;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(currentPreview.transform.position, 0.4f);
        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag("Tower") || col.CompareTag("Obstacle"))
            {
                canPlace = false;
                break;
            }
        }

        Tower tower = towerPrefabToBuild.GetComponent<Tower>();
        if (tower != null && GameManager.Instance.GetCurrentMoney() < tower.GetCost())
        {
            canPlace = false;
        }

        previewRenderer.color = canPlace ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
    }

    private void PlaceTower()
    {
        Tower tower = towerPrefabToBuild.GetComponent<Tower>();
        if (tower == null) return;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(currentPreview.transform.position, 0.4f);
        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag("Tower") || col.CompareTag("Obstacle"))
            {
                Debug.Log("❌ Cannot place tower here - blocked!");
                return;
            }
        }

        if (!GameManager.Instance.TrySpendMoney(tower.GetCost()))
        {
            Debug.Log("❌ Not enough money!");
            return;
        }

        GameObject newTower = Instantiate(towerPrefabToBuild, currentPreview.transform.position, Quaternion.identity);
        newTower.tag = "Tower";
        occupiedPositions.Add(currentPreview.transform.position);

        Debug.Log($"✓ {tower.GetTowerName()} placed at {newTower.transform.position}");
        CancelPlacement();
    }

    private void CancelPlacement()
    {
        if (currentPreview != null) Destroy(currentPreview);
        currentPreview = null;
        towerPrefabToBuild = null;
        isPlacing = false;
        Debug.Log("❌ Tower placement cancelled");
    }

    public bool IsPlacing() => isPlacing;
}
