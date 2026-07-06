using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public GameObject m_CoinPrefab;
    public float m_SpawnInterval = 4f;
    public Vector3 m_SpawnAreaCenter;
    public Vector3 m_SpawnAreaSize;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnCoin), 1f, m_SpawnInterval);
    }

    private void SpawnCoin()
    {
        float posX = Random.Range(m_SpawnAreaCenter.x - m_SpawnAreaSize.x / 2f, m_SpawnAreaCenter.x + m_SpawnAreaSize.x / 2f);
        float posZ = Random.Range(m_SpawnAreaCenter.z - m_SpawnAreaSize.z / 2f, m_SpawnAreaCenter.z + m_SpawnAreaSize.z / 2f);

        Vector3 spawnPosition = new(posX, m_SpawnAreaCenter.y, posZ);
        Instantiate(m_CoinPrefab, spawnPosition, Quaternion.identity);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(m_SpawnAreaCenter, m_SpawnAreaSize);
    }
}