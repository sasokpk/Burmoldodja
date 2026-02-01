using ManagedBass;
using System;


namespace C3.Audio
{
    /// <summary>
    /// Реализация проигрывателя MP3 с использованием BASS библиотеки
    /// </summary>
    public class MusicPlayerMP3 : IMusicPlayer
    {
        private int _stream;
        private bool _initialized = false;

        public double CurrentTime => Bass.ChannelBytes2Seconds(_stream, Bass.ChannelGetPosition(_stream));

        public void Load(string path)
        {
            if (!_initialized)
            {
                if (!Bass.Init())
                    throw new Exception("Bass initialization failed");
                _initialized = true;
            }

            _stream = Bass.CreateStream(path, 0, 0, BassFlags.Default);
            if (_stream == 0)
                throw new Exception($"Failed to load audio file: {path}");
        }

        public void Play()
        {
            Bass.ChannelPlay(_stream);
        }

        public void Stop()
        {
            Bass.ChannelStop(_stream);
        }

        public void Dispose()
        {
            if (_stream != 0)
                Bass.StreamFree(_stream);
            
            if (_initialized)
                Bass.Free();
        }
    }
}
