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

    private BallData m_Player1Ball;
    private bool m_Player1UseFirstColor;
    private BallData m_Player2Ball;
    private bool m_Player2UseFirstColor;

    public BallData[] Balls => m_Balls;

    public void SelectPlayer1(BallData ball, bool useFirstColor)
    {
        m_Player1Ball = ball;
        m_Player1UseFirstColor = useFirstColor;
    }

    public void SelectPlayer2(BallData ball, bool useFirstColor)
    {
        m_Player2Ball = ball;
        m_Player2UseFirstColor = useFirstColor;
    }

    public void ConfirmPlayer1()
    {
        m_P1Ready = true;
        TryStart();
    }

    public void ConfirmPlayer2()
    {
        m_P2Ready = true;
        TryStart();
    }

    public void TryStart()
    {
        if (!m_P1Ready || !m_P2Ready) return;

        GameManager.Singleton.SetPlayers(m_Player1Ball, m_Player1UseFirstColor, m_Player2Ball, m_Player2UseFirstColor);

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