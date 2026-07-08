using UnityEngine;
using UnityEngine.InputSystem;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] private BallController m_Player1Prefab;
    [SerializeField] private BallController m_Player2Prefab;
    [SerializeField] private Transform m_Player1Spawn;
    [SerializeField] private Transform m_Player2Spawn;
    [SerializeField] private CameraManager m_CameraManager;

    private void Start()
    {
        SpawnPlayers();
    }

    private void SpawnPlayers()
    {
        if (m_Player1Prefab == null || m_Player2Prefab == null) return;

        BallController p1 = Instantiate(m_Player1Prefab, m_Player1Spawn.position, Quaternion.identity);
        BallController p2 = Instantiate(m_Player2Prefab, m_Player2Spawn.position, Quaternion.identity);

        p1.Initialize(GameManager.Singleton.Player1Data, 1, GameManager.Singleton.Player1Color);
        p2.Initialize(GameManager.Singleton.Player2Data, 2, GameManager.Singleton.Player2Color);

        p1.opponent = p2;
        p2.opponent = p1;

        if (m_CameraManager != null)
        {
            m_CameraManager.AssignPlayer(p1.transform, 1);
            m_CameraManager.AssignPlayer(p2.transform, 2);
        }

        if (p1.TryGetComponent<PlayerInput>(out var pi1))
        {
            pi1.camera = Camera.main;
        }
    }
}