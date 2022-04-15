using System.Collections.Generic;
using System.IO;
using Game.Scripts.Core.Tools;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.Mods.Components
{
    [System.Serializable]
    public class CharacterComponent : BasicComponent
    {
        public CharacterData Data;
        public CharacterAttack Attack;
        public CharacterObtaining Obtaining = new();
        public CharacterVisual Visual = new();

        [YamlIgnore] public Sprite Art;
        public float CharacterPixelHeight;
        public float CharacterHeight;

        [YamlMember(Alias = "art")]
        public string ArtPath;
        
        internal override void Init(string modId, string modPath, string componentPath)
        {
            base.Init(modId, modPath, componentPath);
            
            var absComponentPath = Path.Combine(modPath, componentPath);

            if (Data is null || Attack is null)
            {
                var value = Data is null && Attack is null
                    ? "Data and Attack"
                    : Data is null
                        ? "Data"
                        : "Attack";
                NotLoaded(componentPath, $"Section {value} was not declared");
                return;
            }
            
            if (!Animations.ContainsKey("idle") || !Animations.ContainsKey("attack1"))
            {
                var value = !Animations.ContainsKey("idle") && !Animations.ContainsKey("attack1")
                    ? "\"idle\" and \"attack1\""
                    : !Animations.ContainsKey("idle")
                        ? "\"idle\""
                        : "\"attack1\"";
                NotLoaded(componentPath, $"Character doesn't contain {value} animations");
                return;
            }
            
            Data.Dash ??= new CharacterDash();
            Obtaining ??= new CharacterObtaining();
            Visual ??= new CharacterVisual();
            
            #region DATA
            if (Data.Hp is < 1 or > 100)
            {
                NotLoaded(componentPath, "Character HP can not be less than 1 or more than 100");
                return;
            }
            
            Data.Def = Data.Def is < 1 or > 100 ? 0 : Data.Def;
            Data.DefRegen = Data.Def == 0 || Data.DefRegen is < 0 or > 100 ? 0 : Data.DefRegen;
            Data.Speed = Data.Speed is < 0.1f or > 5.0f ? 1.0f : Data.Speed;

            if (Data.Dash.Type != CharacterDashType.None)
            {
                Data.Dash.Stamina = Data.Dash.Stamina is < 1 or > 30 ? 3 : Data.Dash.Stamina;
                Data.Dash.Length = Data.Dash.Length is < 1 or > 12 ? 6 : Data.Dash.Length;
                Data.Dash.Cooldown = Data.Dash.Cooldown is < 0.1f or > 100f ? 0.5f : Data.Dash.Cooldown;
                Data.Dash.Regen = Data.Dash.Regen is < 0f or > 100f ? 0f : Data.Dash.Regen;
            }
            else
            {
                Data.Dash.Stamina = 0;
                Data.Dash.Length = 0;
                Data.Dash.Cooldown = 0;
                Data.Dash.Regen = 0;
            }
            #endregion

            #region OBTAINING
            Obtaining.Cost = Obtaining.Method != CharacterObtainingType.Recruitment || 
                             Obtaining.Cost < 10 ? 10 : Obtaining.Cost;
            
            Obtaining.Chance = Obtaining.Method != CharacterObtainingType.Salvation || 
                               Obtaining.Chance is < 0.1f or > 0.9f ? 0.1f : Obtaining.Chance;
            
            Obtaining.PortalLevel = Obtaining.Method != CharacterObtainingType.Salvation || 
                                    Obtaining.PortalLevel is < 1 or > 3 ? 1 : Obtaining.PortalLevel;
            #endregion

            #region CHARACTER SIZE
            CharacterHeight = CharacterHeight is < 100 or > 250 ? 200 : CharacterHeight;
            
            var animationSizeY = Animations["idle"].Frames[0].rect.size.y;
            CharacterPixelHeight = CharacterPixelHeight <= 0 || CharacterPixelHeight > animationSizeY 
                ? animationSizeY
                : CharacterPixelHeight;
            #endregion
            
            #region ATTACK
            Attack.Critical = Attack.Critical is < 0.5f or > 100 ? 0.5f : Attack.Critical;
            Attack.CriticalChance = Attack.CriticalChance is < 0 or > 1 ? 0.05f : Attack.CriticalChance;
            
            foreach (var (key, value) in Attack.Sequence)
            {
                if (!Animations.ContainsKey(key.ToString().ToLower()))
                {
                    NotLoaded(componentPath, $"{key.ToString().ToLower()} has no animation");
                    return;
                }

                if (value.Frame > Animations[key.ToString().ToLower()].Frames.Count ||
                    value.Frame < 1)
                {
                    NotLoaded(componentPath,
                        $"{key.ToString().ToLower()} does not contain frame number {value.Frame}");
                }

                if (value.Triggers.Contains(null))
                {
                    NotLoaded(componentPath,
                        $"No element of the sequence should be null");
                }

                for (var i = 0; i < value.Triggers.Count; i++)
                {
                    if (value.Triggers[i].Size.y == 0)
                    {
                        Attack.Sequence[key].Triggers[i].Size = 
                            new Vector2(value.Triggers[i].Size.x, CharacterHeight / 100);
                    }
                }
            }
            #endregion

            #region VISUAL
            if (string.IsNullOrEmpty(ArtPath) == false)
            {
                Art = SpriteLoader.TryLoadSprite(Path.Combine(absComponentPath, ArtPath));
            }
            IconPath = Icon != null ? IconPath : string.Empty;

            if (Visual.Color.r < 0 || Visual.Color.g < 0 || Visual.Color.b < 0 || Visual.Color.a < 0 ||
                Visual.Color.r > 255 || Visual.Color.g > 255 || Visual.Color.b > 255 || Visual.Color.a > 255)
            {
                NotLoaded(componentPath, "Color value can not be above more than 255 and less than 0");
                return;
            }
            
            if (ColorUtility.TryParseHtmlString(Visual.ColorHtml, out var color) == false)
            {
                NotLoaded(componentPath, $"Color \"{Visual.ColorHtml}\" is incorrect");
                return;
            }
            
            Visual.Color = color.a == 0 ? new Color(.5f, .5f, .5f, .66f) : color;
            Visual.Width = Visual.Width < 0.1f && Visual.Width > 1f ? 0.9f : Visual.Width;
            #endregion
        }

        [System.Serializable]
        public class CharacterData
        {
            public int Hp;
            public int Def;
            public float DefRegen;
            public float Speed;
            public CharacterDash Dash = new();
        }

        [System.Serializable]
        public class CharacterAttack
        {
            public WeaponType Weapon;
            public float Critical;
            public float CriticalChance;
            public Dictionary<AttackNumber, AttackData> Sequence = new();
        }

        [System.Serializable]
        public class CharacterDash
        {
            public CharacterDashType Type = CharacterDashType.None;
            public int Stamina;
            public float Length;
            public float Cooldown;
            public float Regen;
        }

        [System.Serializable]
        public class CharacterObtaining
        {
            public CharacterObtainingType Method = CharacterObtainingType.None;
            
            // recruitment
            public Currency Currency = Currency.Coin;
            public int Cost;
            
            // salvation
            public Rare Rare = Rare.Common;
            public float Chance;
            
            // summon
            public List<Material> Materials = new();
            public int PortalLevel;
        }

        [System.Serializable]
        public class CharacterVisual
        {
            public TrailType Trail = TrailType.None;

            [YamlIgnore] public Color Color;
            public float Width = 0.9f;

            [YamlMember(Alias = "color")]
            public string ColorHtml = "#00000000";
        }

        [System.Serializable]
        public class AttackData
        {
            public int Damage;
            public int Frame;
            public List<AttackTrigger> Triggers;
        }

        [System.Serializable]
        public class AttackTrigger
        {
            public AttackTriggerShape Shape;
            public Vector2 Size;
            public Vector2 Offset;
            public float Rotation;
        }

        [System.Serializable]
        public class Material
        {
            public string Id;
            public int Count = 1;
        }

        public enum AttackNumber
        {
            Attack1,
            Attack2,
            Attack3,
            Attack4,
            Attack5,
            Attack6
        }

        public enum AttackTriggerShape
        {
            Cube,
            Capsule
        }
        
        public enum TrailType
        {
            None,
            Color,
            Shadows,
        }

        public enum CharacterObtainingType
        {
            None,
            FreeForStart,
            Recruitment,
            Salvation,
            Summon
        }

        public enum CharacterDashType
        {
            None,
            Dash
        }

        public enum WeaponType
        {
            None,
            Gauntlet,
            Sword,
            Spear,
            Staff,
            Claw,
        }
    }
}