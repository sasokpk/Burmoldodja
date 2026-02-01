using OpenTK.Windowing.GraphicsLibraryFramework;
using C3.Core;
using System;
using System.Collections.Generic;

namespace C3.Game
{
    /// <summary>
    /// Обработчик входных данных клавиатуры
    /// </summary>
    public class InputHandler
    {
        private readonly Dictionary<GameAction, Keys> _keybinds;

        public InputHandler()
        {
            _keybinds = new Dictionary<GameAction, Keys>
            {
                { GameAction.Column1, Keys.A },
                { GameAction.Column2, Keys.S },
                { GameAction.Column3, Keys.K },
                { GameAction.Column4, Keys.L },
                { GameAction.Change_song, Keys.Space},
                { GameAction.Pause_press, Keys.M}
            };
        }

        public void SetKeybind(GameAction action, Keys key)
        {
            _keybinds[action] = key;
        }

        public void ProcessInput(KeyboardState keyboardState, Action<GameAction> onActionPressed)
        {
            foreach (var keybind in _keybinds)
            {
                if (keyboardState.IsKeyPressed(keybind.Value))
                    onActionPressed(keybind.Key);
            }
        }
    }
}
