using System;
public static class GameEvents
{
    public static Action<int> OnAppleCaught;   // передаём количество очков
    public static Action OnAppleMissed;        // потеря жизни
}