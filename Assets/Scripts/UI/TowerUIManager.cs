using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TowerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject basicTowerPrefab;
    [SerializeField] private GameObject rapidFireTowerPrefab;
    [SerializeField] private GameObject slowTowerPrefab;
    [SerializeField] private Button basicTowerButton;
    [SerializeField] private Button rapidFireTowerButton;
    [SerializeField] private Button slowTowerButton;
    [SerializeField] private TextMeshProUGUI basicCostText;
    [SerializeField] private TextMeshProUGUI rapidFireCostText;
    [SerializeField] private TextMeshProUGUI slowCostText;

    private TowerPlacement towerPlacement;

    private void Start()
    {
        towerPlacement = FindObjectOfType<TowerPlacement>();

        if (basicTowerButton != null)
        {
            basicTowerButton.onClick.AddListener(() => SelectBasicTower());
        }
        if (rapidFireTowerButton != null)
        {
            rapidFireTowerButton.onClick.AddListener(() => SelectRapidFireTower());
        }
        if (slowTowerButton != null)
        {
            slowTowerButton.onClick.AddListener(() => SelectSlowTower());
        }

        UpdateTowerCosts();
        Debug.Log("✓ TowerUIManager initialized");
    }

    public void SelectBasicTower()
    {
        if (towerPlacement != null && basicTowerPrefab != null)
        {
            towerPlacement.StartPlacingTower(basicTowerPrefab);
            Debug.Log("🏯 Selected Basic Tower");
        }
    }

    public void SelectRapidFireTower()
    {
        if (towerPlacement != null && rapidFireTowerPrefab != null)
        {
            towerPlacement.StartPlacingTower(rapidFireTowerPrefab);
            Debug.Log("🏯 Selected Rapid Fire Tower");
        }
    }

    public void SelectSlowTower()
    {
        if (towerPlacement != null && slowTowerPrefab != null)
        {
            towerPlacement.StartPlacingTower(slowTowerPrefab);
            Debug.Log("🏯 Selected Slow Tower");
        }
    }

    private void UpdateTowerCosts()
    {
        if (basicCostText != null && basicTowerPrefab != null)
        {
            Tower tower = basicTowerPrefab.GetComponent<Tower>();
            if (tower != null) basicCostText.text = $"${tower.GetCost()}";
        }

        if (rapidFireCostText != null && rapidFireTowerPrefab != null)
        {
            Tower tower = rapidFireTowerPrefab.GetComponent<Tower>();
            if (tower != null) rapidFireCostText.text = $"${tower.GetCost()}";
        }

        if (slowCostText != null && slowTowerPrefab != null)
        {
            Tower tower = slowTowerPrefab.GetComponent<Tower>();
            if (tower != null) slowCostText.text = $"${tower.GetCost()}";
        }
    }
}
