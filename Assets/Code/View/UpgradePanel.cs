using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : Singleton<UpgradePanel>
{
    public GameObject upgradePanel;

    private TowerController currentTower;

    public TMP_Text damageText;
    public TMP_Text rangeText;
    public TMP_Text speedText;
    public TMP_Text sellValueText;
    public TMP_Text upgradeCostText;

    public Image towerImage;

    protected override void Awake()
    {
        base.Awake();

        if (upgradePanel != null)
            upgradePanel.SetActive(false);
    }

    public void OpenPanel(TowerController tower)
    {
        currentTower = tower;

        if (upgradePanel != null)
            upgradePanel.SetActive(true);

        UpdateUI();
    }

    public void ClosePanel()
    {
        currentTower = null;

        if (upgradePanel != null)
            upgradePanel.SetActive(false);
    }

    private void UpdateUI()
    {
        if (currentTower == null)
            return;

        if (damageText != null)
            damageText.text = $"Damage: {currentTower.Damage}";

        if (rangeText != null)
            rangeText.text = $"Range: {currentTower.AttackRange}";

        if (speedText != null)
            speedText.text = $"Cooldown: {currentTower.AttackSpeed}";

        if (towerImage != null && currentTower.Sprite != null)
            towerImage.sprite = currentTower.Sprite.sprite;

        if (sellValueText != null)
            sellValueText.text = $"Sell Value: {currentTower.sellValue}";

        if (upgradeCostText != null)
            upgradeCostText.text = $"Upgrade: {currentTower.upgradeCost}";
    }

    public void SellTower()
    {
        if (currentTower == null)
            return;
        BoardManager.Manager.playerModel.GainMoney(currentTower.sellValue);

        Destroy(currentTower.gameObject);

        currentTower = null;

        if (upgradePanel != null)
            upgradePanel.SetActive(false);
    }

    public void Upgrade()
    {
        if (currentTower == null)
            return;
        if (BoardManager.Manager.playerModel.Money < currentTower.upgradeCost)
        {
            Debug.Log("Not enough coins to upgrade!");
            return;
        }
        BoardManager.Manager.playerModel.LoseMoney(currentTower.upgradeCost);

        currentTower.Upgrade();

        UpdateUI();
    }
}
