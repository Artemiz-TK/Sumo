using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Singleton { get; private set; }

    public BallData Player1Data { get; private set; }
    public BallData Player2Data { get; private set; }

    private CancellationTokenSource m_Cts;

    public int WinsRequired = 2;

    private int m_P1Wins;
    private int m_P2Wins;

    public int WinningPlayerId { get; private set; }

    public int playerIdOne { get; private set; }
    public int playerIdTwo { get; private set; }

    public int P1Wins => m_P1Wins;
    public int P2Wins => m_P2Wins;

    private void Awake()
    {
        if (Singleton != null)
        {
            Destroy(gameObject);
            return;
        }

        Singleton = this;
        m_Cts = new CancellationTokenSource();

        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        if (SceneManager.GetActiveScene().name == "_Boot")
        {
            await LoadSelectionAsync();
        }
    }

    private void OnDestroy()
    {
        if (m_Cts != null)
        {
            m_Cts.Cancel();
            m_Cts.Dispose();
        }
    }

    public void SetPlayers(
        BallData p1,
        BallData p2)
    {
        Player1Data = p1;
        Player2Data = p2;

        m_P1Wins = 0;
        m_P2Wins = 0;
    }

    public void NotifyFall(int fallenPlayer)
    {
        int winner =
            fallenPlayer == 1 ? 2 : 1;

        if (winner == 1)
            m_P1Wins++;
        else
            m_P2Wins++;

        MatchEvents.OnScoreChanged?.Invoke(
            m_P1Wins,
            m_P2Wins);

        if (m_P1Wins >= WinsRequired)
        {
            FinishMatch(1);
            return;
        }

        if (m_P2Wins >= WinsRequired)
        {
            FinishMatch(2);
            return;
        }

        SceneManager.LoadScene("Gameplay");
        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);
    }

    public void SetPlayerIdOne(int id)
    {
        playerIdOne = id;
    }

    public void SetPlayerIdTwo(int id)
    {
        playerIdTwo = id;
    }

    private void FinishMatch(int winner)
    {
        WinningPlayerId = winner;

        MatchEvents.OnMatchWon?.Invoke(winner);

        SceneManager.LoadScene("Victory");
    }

    public void StartGameplay()
    {
        SceneManager.LoadScene("Gameplay");
        SceneManager.LoadScene("GUI", LoadSceneMode.Additive);
    }

    public void ReturnToSelection()
    {
        SceneManager.LoadScene("Selection");
    }

    public async Awaitable LoadSelectionAsync()
    {
        await Awaitable.WaitForSecondsAsync(1.4f, m_Cts.Token);
        await SceneManager.LoadSceneAsync("Selection");
    }
}