using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using C3.Core;
using C3.Audio;
using C3.Graphics;
using C3.Utils;
using System;
using System.Collections.Generic;


namespace C3.Game
{
    /// <summary>
    /// Главный менеджер игры - управляет всеми системами
    /// </summary>
    public class GameManager : GameWindow
    {
        private IMusicPlayer _music;
        private Renderer _renderer;
        private GameLogic _gameLogic;
        private InputHandler _inputHandler;
        private HitJudge _hitJudge;

        private List<Note> _notes = new();
        private double _gameTime = 0;

        public GameManager(GameWindowSettings gws, NativeWindowSettings nws)
            : base(gws, nws)
        {
        }

        protected override void OnLoad()
        {
            base.OnLoad();

            // Инициализация систем
            _music = new MusicPlayerMP3();
            _renderer = new Renderer();
            _gameLogic = new GameLogic(ClearNotes);
            _inputHandler = new InputHandler();
            _hitJudge = new HitJudge();

            // Загрузка ресурсов
            _music.Load("audio.mp3");
            _notes = QuaParser.Load("175730.txt");

            // OpenGL конфигурация
            GL.ClearColor(0, 0, 0, 1);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            // Инициализация рендера
            _renderer.Initialize();

            // Запуск музыки
            _music.Play();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);

            if (_gameLogic.State == GameState.GameOver)
                return;

            _gameTime = _music.CurrentTime;

            if (_gameTime < 0)
                return;

            // Обработка входа
            _inputHandler.ProcessInput(KeyboardState, action => Judge(action));

            // Проверка пропущенных нот
            for (int i = 0; i < _notes.Count; i++)
            {
                var note = _notes[i];
                if (!note.IsHited && _gameTime > note.HitTime + HitWindows.Miss)
                {
                    _gameLogic.ApplyHit(HitResult.Miss);
                    note.IsHited = true;
                    
                    // Проверяем, не был ли список очищен при game over
                    if (i < _notes.Count)
                    {
                        _notes[i] = note;
                        LogHit(HitResult.Miss, note);
                    }
                }
            }
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);

            _renderer.BeginFrame();

            // Рендер UI элементов
            _renderer.RenderJudgeLines();

            // Рендер нот
            foreach (var note in _notes)
            {
                if (note.IsHited) continue;

                double progress = GetNoteProgress(note);
                if (progress < 0 || progress > 1) continue;

                _renderer.RenderNote(note, (float)progress);
            }

            // Рендер полоски здоровья
            float healthPercent = (float)_gameLogic.Life / GameConstants.MaxLife;
            _renderer.RenderHealthBar(healthPercent);

            SwapBuffers();
        }

        protected override void OnUnload()
        {
            _renderer?.Dispose();
            _music?.Dispose();
            base.OnUnload();
        }

        private double GetNoteProgress(Note note)
        {
            return 1.0 - (note.HitTime - _gameTime) / GameConstants.NoteScrollTime;
        }

        private void Judge(GameAction action)
        {
            for (int i = 0; i < _notes.Count; i++)
            {
                var note = _notes[i];
                
                if (note.IsHited || note.Column != action)
                    continue;

                var result = _hitJudge.TryJudgeNote(note, _gameTime);
                if (result.HasValue)
                {
                    _gameLogic.ApplyHit(result.Value);
                    note.IsHited = true;
                    
                    // Проверяем, не был ли список очищен при game over
                    if (i < _notes.Count)
                    {
                        _notes[i] = note;  // Update the list with modified struct
                        LogHit(result.Value, note);
                    }
                    break;
                }
            }
        }

        private void LogHit(HitResult result, Note note)
        {
            Console.WriteLine(
                $"{result} | {note.Column} | {_gameTime:F3} | " +
                $"Score: {_gameLogic.Score} | Life: {_gameLogic.Life} | " +
                $"Accuracy: {_gameLogic.Accuracy:F2}% | Combo: {_gameLogic.Combo}"
            );
        }

        /// <summary>
        /// Удаляет все ноты с карты
        /// </summary>
        private void ClearNotes()
        {
            _notes.Clear();
        }
    }
}
