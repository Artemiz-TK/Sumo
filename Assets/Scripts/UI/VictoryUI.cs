using TMPro;
using UnityEngine;

public class VictoryUI : MonoBehaviour
{
    [SerializeField] private TMP_Text m_WinnerText;
    [SerializeField] private TMP_Text m_BallText;

    private void Start()
    {
        int winnerId = GameManager.Singleton.WinningPlayerId;

        m_WinnerText.text = $"Jogador {winnerId} venceu!";

        BallData winnerBall = winnerId == 1 ? GameManager.Singleton.Player1Data : GameManager.Singleton.Player2Data;

        m_BallText.text = $"Bolinha: {winnerBall.ballName}";
    }

    public void BackToSelection()
    {
        GameManager.Singleton.ReturnToSelection();
    }
}