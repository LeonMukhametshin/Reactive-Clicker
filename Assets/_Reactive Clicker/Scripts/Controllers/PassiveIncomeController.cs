using R3;
using System;
using UnityEngine;

public class PassiveIncomeController : MonoBehaviour
{
    private GameState m_gameState;
    private IDisposable m_passiveIncomeSupscription;

    private void Start()
    {
        m_gameState = GameState.instance;
        SetupPassiveIncome();
    }

    private void SetupPassiveIncome()
    {
        m_passiveIncomeSupscription = Observable
            .Interval(TimeSpan.FromSeconds(1))
            .Where(_ => m_gameState.passiveIncome.Value > 0)
            .Subscribe(_ =>
            {
                m_gameState.AddPoints((int)(m_gameState.passiveIncome.Value 
                    * m_gameState.passiveUpgradeLevel.Value));
            });
    }

    private void OnDestroy()
    {
        m_passiveIncomeSupscription?.Dispose();
    }
}