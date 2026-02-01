using System.Globalization;
using C3.Core;
using System.IO;
using System;
using System.Collections.Generic;

namespace C3.Utils
{
    /// <summary>
    /// Парсер файлов формата .qua (Quaver beatmap format)
    /// </summary>
    public class QuaParser
    {
        public static List<Note> Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Beatmap file not found: {path}");

            var notes = new List<Note>();
            var lines = File.ReadAllLines(path);

            double currentTime = 0;
            bool hasTime = false;
            bool inHitObjects = false;

            foreach (var raw in lines)
            {
                string line = raw.Trim();

                if (line.StartsWith("HitObjects:"))
                {
                    inHitObjects = true;
                    continue;
                }

                if (!inHitObjects)
                    continue;

                if (line.StartsWith("- StartTime:"))
                {
                    currentTime = double.Parse(
                        line.Split(':')[1],
                        CultureInfo.InvariantCulture
                    ) / 1000.0;

                    hasTime = true;
                    continue;
                }

                if (hasTime && line.StartsWith("Lane:"))
                {
                    int lane = int.Parse(line.Split(':')[1].Trim());

                    GameAction column = lane switch
                    {
                        1 => GameAction.Column1,
                        2 => GameAction.Column2,
                        3 => GameAction.Column3,
                        4 => GameAction.Column4,
                        _ => throw new Exception($"Invalid lane: {lane}")
                    };

                    notes.Add(new Note(column, currentTime));
                    hasTime = false;
                }
            }

            return notes;
        }
    }
}
