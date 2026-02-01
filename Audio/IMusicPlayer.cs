namespace C3.Audio
{
    /// <summary>
    /// Интерфейс для проигрывания музыки
    /// </summary>
    public interface IMusicPlayer
    {
        double CurrentTime { get; }
        void Load(string path);
        void Play();
        void Stop();
        void Dispose();
    }
}
