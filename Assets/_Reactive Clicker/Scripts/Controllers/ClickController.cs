using R3;
using UnityEngine;
using UnityEngine.UI;

public class ClickController : MonoBehaviour
{
    [SerializeField] private Button m_clickButton;

    private GameState m_gameState;

    private void Start()
    {
        m_gameState = GameState.instance;
        SetupClickStream();
    }

    private void SetupClickStream()
    {
        m_clickButton.onClick
            .AsObservable()
            .Subscribe(_ =>
            {
                m_gameState.AddPoints(m_gameState.clickPower.Value);
            })
            .AddTo(this);
    }
}
