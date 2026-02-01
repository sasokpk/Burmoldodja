namespace C3.Core
{
    /// <summary>
    /// Игровые колонны/полосы
    /// </summary>
    public enum GameAction
    {
        Column1,
        Column2,
        Column3,
        Column4,
        Restart,
        Pause_press,
        Change_song
    }

    /// <summary>
    /// Состояния игры
    /// </summary>
    public enum GameState
    {
        Playing,
        Pause,
        GameOver
    }

    /// <summary>
    /// Результаты попаданий
    /// </summary>
    public enum HitResult
    {
        Marvelios,
        Perfect,
        Great,
        Good,
        Bad,
        Miss
    }
}
