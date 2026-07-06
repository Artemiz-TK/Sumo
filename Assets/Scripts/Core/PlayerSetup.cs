using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerSetup : MonoBehaviour
{
    [SerializeField] private Camera player1Camera;
    [SerializeField] private Camera player2Camera;
    [SerializeField] private CinemachineCamera cmP1;
    [SerializeField] private CinemachineCamera cmP2;

    private int playerCount = 0;

    private void Start()
    {
        StartCoroutine(WaitForDataAndJoin());
    }

    private IEnumerator WaitForDataAndJoin()
    {
        float timeout = 5f;
        while (timeout > 0f)
        {
            if (GameManager.Singleton != null &&
                GameManager.Singleton.Player1Data != null &&
                GameManager.Singleton.Player2Data != null)
            {
                break;
            }
            yield return null;
            timeout -= Time.deltaTime;
        }

        if (GameManager.Singleton == null ||
            GameManager.Singleton.Player1Data == null ||
            GameManager.Singleton.Player2Data == null)
        {
            yield break;
        }

        JoinPlayers();
    }

    private void JoinPlayers()
    {
        if (Keyboard.current == null)
        {
            return;
        }
    }

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        var ball = playerInput.GetComponent<BallController>();
        if (ball == null)
        {
            return;
        }

        if (playerCount == 0)
        {
            playerInput.camera = player1Camera;
            cmP1.Follow = ball.transform;
            cmP1.LookAt = ball.transform;
            if (GameManager.Singleton?.Player1Data != null)
                ball.Initialize(GameManager.Singleton.Player1Data, 1);
        }
        else if (playerCount == 1)
        {
            playerInput.camera = player2Camera;
            cmP2.Follow = ball.transform;
            cmP2.LookAt = ball.transform;
            if (GameManager.Singleton?.Player2Data != null)
                ball.Initialize(GameManager.Singleton.Player2Data, 2);
        }

        playerCount++;

        if (playerCount == 2)
        {
            var balls = FindObjectsByType<BallController>(FindObjectsSortMode.None);
            if (balls.Length >= 2)
            {
                balls[0].opponent = balls[1];
                balls[1].opponent = balls[0];
            }
        }
    }
}