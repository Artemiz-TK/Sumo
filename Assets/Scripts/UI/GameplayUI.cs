using TMPro;
using UnityEngine;

public class GameplayUI : MonoBehaviour
{
    [Header("Players")]
    [SerializeField] private TMP_Text m_CoinsP1;
    [SerializeField] private TMP_Text m_WinsP1;
    [SerializeField] private TMP_Text m_CooldownTextP1;

    [SerializeField] private TMP_Text m_CoinsP2;
    [SerializeField] private TMP_Text m_WinsP2;
    [SerializeField] private TMP_Text m_CooldownTextP2;

    private BallController m_Player1;
    private BallController m_Player2;

    private void Start()
    {
        FindPlayers();
        MatchEvents.OnScoreChanged += UpdateScore;
        MatchEvents.OnCoinsChanged += OnCoinsChanged;

        if (GameManager.Singleton != null)
        {
            UpdateScore(GameManager.Singleton.P1Wins, GameManager.Singleton.P2Wins);
        }
        else
        {
            UpdateScore(0, 0);
        }
    }

    private void Update()
    {
        UpdateCooldownUI();
    }

    private void OnDestroy()
    {
        MatchEvents.OnScoreChanged -= UpdateScore;
        MatchEvents.OnCoinsChanged -= OnCoinsChanged;
    }

    private void FindPlayers()
    {
        BallController[] balls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
        foreach (var ball in balls)
        {
            if (ball.PlayerId == 1) m_Player1 = ball;
            else m_Player2 = ball;
        }
    }

    private void UpdateScore(int p1Wins, int p2Wins)
    {
        m_WinsP1.text = $"Rounds: {p1Wins}";
        m_WinsP2.text = $"Rounds: {p2Wins}";
    }

    private void OnCoinsChanged(int playerId, int coins)
    {
        if (playerId == 1)
            m_CoinsP1.text = $"Ball {playerId} Coins: {coins}";
        else
            m_CoinsP2.text = $"Ball {playerId} Coins: {coins}";
    }

    private void UpdateCooldownUI()
    {
        if (m_Player1 != null)
            UpdatePlayerCooldown(m_Player1, m_CooldownTextP1);

        if (m_Player2 != null)
            UpdatePlayerCooldown(m_Player2, m_CooldownTextP2);
    }

    private void UpdatePlayerCooldown(BallController player, TMP_Text text)
    {
        if (text == null)
            return;

        float progress = player.GetCooldownProgress();

        if (progress >= 1f)
        {
            text.text = "Ready";
        }
        else
        {
            float remaining = (1f - progress) * player.BallData.forceCooldownTime;
            text.text = remaining.ToString("F1") + "s";
        }
    }
}