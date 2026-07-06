using UnityEngine;
using Unity.Cinemachine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera m_CMP1;
    [SerializeField] private CinemachineCamera m_CMP2;

    public void AssignPlayer(Transform target, int playerId)
    {
        if (playerId == 1)
        {
            m_CMP1.Follow = target;
            m_CMP1.LookAt = target;
        }
        else
        {
            m_CMP2.Follow = target;
            m_CMP2.LookAt = target;
        }
    }
}