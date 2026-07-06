using System.Collections;
using UnityEngine;

public class SelectManager : MonoBehaviour
{
    [SerializeField]
    private BallData[] m_Balls;

    private BallData m_Player1Choice;
    private BallData m_Player2Choice;

    private bool m_P1Ready;
    private bool m_P2Ready;

    private int m_PlayerIdOne;
    private int m_PlayerIdTwo;

    [SerializeField] private GameObject m_Panel;

    private Coroutine m_StartGameplayCoroutine;

    public void SelectPlayer1(int index)
    {
        m_PlayerIdOne = index;
        m_Player1Choice = m_Balls[index];
    }

    public void SelectPlayer2(int index)
    {
        m_PlayerIdTwo = index;
        m_Player2Choice = m_Balls[index];
    }

    public void ConfirmPlayer1()
    {
        m_P1Ready = true;
        TryStart();
        GameManager.Singleton?.SetPlayerIdOne(m_PlayerIdOne);
    }

    public void ConfirmPlayer2()
    {
        m_P2Ready = true;
        TryStart();
        GameManager.Singleton?.SetPlayerIdTwo(m_PlayerIdTwo);
    }

    public void Press()
    {
        Debug.Log("Pressed");
    }

    private void TryStart()
    {
        if (!m_P1Ready || !m_P2Ready)
            return;

        GameManager.Singleton.SetPlayers(m_Player1Choice, m_Player2Choice);

        if (m_StartGameplayCoroutine != null)
            StopCoroutine(m_StartGameplayCoroutine);

        m_StartGameplayCoroutine = StartCoroutine(StartGameplayRoutine());
    }

    private IEnumerator StartGameplayRoutine()
    {
        m_Panel.SetActive(false);

        yield return null;

        GameManager.Singleton.StartGameplay();
    }
}