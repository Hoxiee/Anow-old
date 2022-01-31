using System.IO;
using UnityEngine;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Game.Scripts.Core.Tools
{
    public static class YamlDeserializer
    {
        public static T TryDeserialize<T>(TextReader input)
        {
            try
            {
                return new DeserializerBuilder()
                    .WithNamingConvention(UnderscoredNamingConvention.Instance)
                    .IncludeNonPublicProperties()
                    .Build()
                    .Deserialize<T>(input);
            }
            catch (YamlException e)
            {
                return default;
            }
        }
    }
}