using R3;
using System;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState instance { get; private set; }

    public ReactiveProperty<int> points { get; private set; }   
    public ReactiveProperty<int> clickPower { get; private set; }
    public ReactiveProperty<float> passiveIncome { get; private set; }

    public ReactiveProperty<int> clickUpgradeLevel { get; private set; }    
    public ReactiveProperty<int> passiveUpgradeLevel { get; private set; }

    private void Awake()
    {
        if(instance is null)
        {
            instance = this;
            InitializeState();
        }
        else
        {
            Destroy(this.gameObject); 
        }
    }

    private void InitializeState()
    {
        points = new ReactiveProperty<int>(0).AddTo(this);
        clickPower = new ReactiveProperty<int>(1).AddTo(this);
        passiveIncome = new ReactiveProperty<float>(0.5f).AddTo(this);

        clickUpgradeLevel = new ReactiveProperty<int>(1).AddTo(this);
        passiveUpgradeLevel = new ReactiveProperty<int>(2).AddTo(this);
    }

    public void AddPoints(int amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Amount can`t be less or equals 0");
        }

        points.Value += amount;
    }

    public bool TrySpendPoints(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount can`t be less or equals 0");
        }

        if (points.Value < amount)
        {
            return false;
        }

        points.Value -= amount;

        return true;
    }
}