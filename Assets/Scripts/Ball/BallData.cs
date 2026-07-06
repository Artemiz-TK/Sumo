using UnityEngine;

[CreateAssetMenu(fileName = "NewBallData", menuName = "Sumo/BallData")]
public class BallData : ScriptableObject
{
    public string ballName;
    public float initialVelocity;
    public float basePushForce;
    public float baseMass;
    public float visualScale = 1f;
    public float forceCooldownTime = 2f;

    public Color player1Color;
    public Color player2Color;
}