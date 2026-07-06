using System;

public static class MatchEvents
{
    public static Action<BallData, int> OnCharacterSelected;
    public static Action OnBothPlayersReady;

    public static Action<int> OnRoundWon;
    public static Action<int> OnMatchWon;

    public static Action<int, int> OnScoreChanged;
    public static Action<int, int> OnCoinsChanged;
}