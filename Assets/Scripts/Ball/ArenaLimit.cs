using UnityEngine;

public class ArenaLimit : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        if (other != null && other.TryGetComponent<BallController>(out var ball))
        {
            GameManager.Singleton.NotifyFall(ball.PlayerId);
        }
    }
}