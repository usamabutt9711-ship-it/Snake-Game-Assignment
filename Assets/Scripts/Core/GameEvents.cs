using System;

public static class GameEvents
{
    public static event Action<int> OnNumberCollected;
    public static event Action OnFinishReached;

    public static void NumberCollected(int value)
    {
        OnNumberCollected?.Invoke(value);
    }

    public static void FinishReached()
    {
        OnFinishReached?.Invoke();
    }
}
