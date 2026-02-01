namespace C3.Core
{
    /// <summary>
    /// Настройки окон для определения точности попадания
    /// </summary>
    public static class HitWindows
    {
        public const double Marvelios = 0.018;
        public const double Perfect = 0.043;
        public const double Great = 0.076;
        public const double Good = 0.106;
        public const double Bad = 0.127;
        public const double Miss = 0.164;
    }

    /// <summary>
    /// Константы игровой механики
    /// </summary>
    public static class GameConstants
    {
        public const double NoteScrollTime = 0.4;
        public const float JudgeLineY = -0.8f;
        public const int MaxLife = 100;
        
        public const int MarveliosScore = 300;
        public const int PerfectScore = 250;
        public const int GreatScore = 150;
        public const int GoodScore = 100;
        public const int BadScore = 50;
        public const int MissScore = 0;

        public const float MarveliosAccWeight = 1.00f;
        public const float PerfectAccWeight = 0.9825f;
        public const float GreatAccWeight = 0.9000f;
        public const float GoodAccWeight = 0.8025f;
        public const float BadAccWeight = 0.6033f;
        public const float MissAccWeight = 0.00f;

        public const int MarveliosLifeDelta = 20;
        public const int PerfectLifeDelta = 10;
        public const int GreatLifeDelta = -10;
        public const int GoodLifeDelta = -20;
        public const int BadLifeDelta = -30;
        public const int MissLifeDelta = -40;
    }
}
