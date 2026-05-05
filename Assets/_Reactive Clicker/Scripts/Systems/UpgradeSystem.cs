using R3;
using System;
using UnityEngine;

public class UpgradeSystem : MonoBehaviour
{
    public ReadOnlyReactiveProperty<int> clickUpdradeCost { get; private set; }
    public ReadOnlyReactiveProperty<int> passiveUpgradeConst { get; private set; }

    [SerializeField][Range(0, 100)] private int m_clickUpgradeBaseCost = 10;
    [SerializeField][Range(0, 100)] private int m_passiveUpgradeBaseCost = 50;
    [SerializeField][Range(0, 10)] private float m_constMultiplier = 1.5f;

    private GameState m_gameState;

    public void Start()
    {
        m_gameState = GameState.instance;
        SetupUpgradeCosts();
    }

    private void SetupUpgradeCosts()
    {
        clickUpdradeCost = m_gameState
            .clickUpgradeLevel
            .Select(level => CalulateCost(m_clickUpgradeBaseCost, level))
            .ToReadOnlyReactiveProperty();

        passiveUpgradeConst = m_gameState
            .passiveUpgradeLevel
            .Select(level => CalulateCost(m_passiveUpgradeBaseCost, level))
            .ToReadOnlyReactiveProperty();
    }

    private int CalulateCost(int baseConst, int level) => 
        baseConst * (int)Math.Pow(m_constMultiplier, level);

    public void BuyClickUpgrade()
    {
        if (m_gameState.TrySpendPoints(clickUpdradeCost.CurrentValue))
        {
            m_gameState.clickUpgradeLevel.Value++;
            m_gameState.clickPower.Value++;
        }
    }

    public void BuyPassiveUpgrade()
    {
        if (m_gameState.TrySpendPoints(passiveUpgradeConst.CurrentValue))
        {
            m_gameState.passiveUpgradeLevel.Value++;
            m_gameState.passiveIncome.Value += 0.5f;
        }
    }
}