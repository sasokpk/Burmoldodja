namespace C3.Core
{
    /// <summary>
    /// Структура ноты в игре
    /// </summary>
    public struct Note
    {
        public GameAction Column { get; set; }
        public double HitTime { get; set; }
        public bool IsHited { get; set; }

        public Note(GameAction column, double hitTime)
        {
            Column = column;
            HitTime = hitTime;
            IsHited = false;
        }
    }
}
