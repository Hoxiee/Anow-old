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
        public Vector2 Offset { get; private set; } = Vector2.zero;
        public List<Sprite> Frames { get; private set; } = new List<Sprite>();
        public float Framerate { get; private set; } = GameConfig.DefaultFramerate;

        public void Init(string name, string componentPath, float framerate = 0)
        {
            Name = name;
            Framerate = Framerate;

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
        }
    }
}