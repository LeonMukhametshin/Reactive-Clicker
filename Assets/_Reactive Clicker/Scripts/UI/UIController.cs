using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private TextMeshProUGUI m_pointsText;
    [SerializeField] private TextMeshProUGUI m_clickPowerText;
    [SerializeField] private TextMeshProUGUI m_passiveIncomeText;

    [Header("Upgrade Buttons")]
    [SerializeField] private Button m_clickUpgradeButton;
    [SerializeField] private TextMeshProUGUI m_clickUpgradeCostText;

    [SerializeField] private Button m_passiveUpgradeButton;
    [SerializeField] private TextMeshProUGUI m_passiveUpgradeCostText;

    private GameState m_gameState;
    private UpgradeSystem m_upgradeSystem;

    private void Start()
    {
        m_gameState = GameState.instance;

        //TODO remove
        m_upgradeSystem = FindFirstObjectByType<UpgradeSystem>();

        BuildUI();
        SetupUpgradeButtons();
    }

    private void BuildUI()
    {
        m_gameState.points
            .Subscribe(points => m_pointsText.text = $"Points: {points}")
            .AddTo(this);

        m_gameState.clickPower
            .Subscribe(points => m_clickPowerText.text = $"Click power: {points}")
            .AddTo(this);

        m_gameState.passiveIncome
            .Subscribe(points => m_passiveIncomeText.text = $"Passice income: {points}")
            .AddTo(this);

        m_upgradeSystem.clickUpdradeCost
            .Subscribe(cost => m_clickUpgradeCostText.text = $"Cost: {cost}")
            .AddTo(this);

        m_upgradeSystem.passiveUpgradeConst
            .Subscribe(cost => m_passiveUpgradeCostText.text = $"Cost: {cost}")
            .AddTo(this);
    }

    private void SetupUpgradeButtons()
    {
        m_clickUpgradeButton.onClick
        .AsObservable()
        .Subscribe(_ => m_upgradeSystem.BuyClickUpgrade())
        .AddTo(this);

        m_passiveUpgradeButton.onClick
            .AsObservable()
            .Subscribe(_ => m_upgradeSystem.BuyPassiveUpgrade())
            .AddTo(this);

        m_gameState.points
            .CombineLatest(m_upgradeSystem.clickUpdradeCost, (points, cost) => points >= cost)
            .Subscribe(canAfford => m_clickUpgradeButton.interactable = canAfford)
            .AddTo(this);

        m_gameState.points
            .CombineLatest(m_upgradeSystem.passiveUpgradeConst, (points, cost) => points >= cost)
            .Subscribe(canAfford => m_passiveUpgradeButton.interactable = canAfford)
            .AddTo(this);
    }
}