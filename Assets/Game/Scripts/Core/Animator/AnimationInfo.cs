using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.Animator
{
    [System.Serializable]
    public class AnimationInfo
    {
        public string Name { get; private set; }
        public string Folder { get; private set; }
        public List<Vector2> Offset { get; private set; }
        public List<Sprite> Frames { get; private set; }
        public float Framerate { get; private set; } = GameConfig.DefaultFramerate;

        public void Init(string name, string componentPath, float framerate = 0)
        {
            Name = name;
            Framerate = Framerate;
            
            Offset ??= new List<Vector2>();
            Frames ??= new List<Sprite>();

            if (Frames == null)
                return;

            var path = Path.Combine(componentPath, "Animations");

            if (!Directory.Exists(path))
                return;

            path = string.IsNullOrEmpty(Folder) ? path : Path.Combine(path, Folder);

            var regex = new Regex(@"^([a-zA-Z]{2,10}[1-8]?)_([[1-9]|[1-2][\d]|3[0-2]).png$");
            var frames = new DirectoryInfo(path).GetFiles("*.png")
                .Where(file => regex.IsMatch(file.Name))
                .Where(file => regex.Match(file.Name).Groups[1].Value == name)
                .OrderBy(file => regex.Match(file.Name).Groups[2].Value)
                .ToList();

            foreach (var sprite in frames.Select(frame => SpriteLoader.TryLoadSprite(frame.FullName)))
            {
                Frames.Add(sprite);
            }

            if (Offset.Count == Frames.Count) return;
            
            if (Offset.Count == 0)
            {
                for (var i = 0; i < Frames.Count; i++)
                {
                    Offset.Add(Vector2.zero);
                }
                return;
            }

            if (Offset.Count > Frames.Count)
            {
                Offset = Offset.Take(Frames.Count).ToList();
                return;
            }

            for (var index = Offset.Count; index < Frames.Count; index++)
            {
                Offset.Add(Offset.Last());
            }
        }
    }
}