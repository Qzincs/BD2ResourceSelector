using System;
using System.Linq;
using System.Reflection;

namespace BD2ResourceSelector
{
    internal sealed class VersionPolicy
    {
        private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public
            | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        internal MethodInfo LoadVersion { get; }
        private readonly PropertyInfo art;
        private readonly PropertyInfo voice;
        private readonly object artV3;
        private readonly object defaultVoice;

        internal VersionPolicy(Type manager)
        {
            LoadVersion = manager.GetMethod("LoadVersion", InstanceMembers, null, Type.EmptyTypes, null);
            if (LoadVersion == null || LoadVersion.ReturnType != typeof(void))
                throw new MissingMethodException(manager.FullName, "void LoadVersion()");

            // Property names are obfuscated. The enum members distinguish the two policies.
            art = FindPolicy(manager, "Default", "V2", "V3");
            voice = FindPolicy(manager, "Default", "R18");
            artV3 = Enum.Parse(art.PropertyType, "V3");
            defaultVoice = Enum.Parse(voice.PropertyType, "Default");
        }

        private static PropertyInfo FindPolicy(Type manager, params string[] members)
        {
            var matches = manager.GetProperties(InstanceMembers).Where(property =>
                property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0
                && property.PropertyType.IsEnum && property.PropertyType.DeclaringType == manager
                && members.All(name => Enum.IsDefined(property.PropertyType, name))).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException($"Expected one policy with {string.Join("/", members)}, found {matches.Length}.");
            return matches[0];
        }

        internal void Apply(object manager)
        {
            art.SetValue(manager, artV3);
            voice.SetValue(manager, defaultVoice);
        }
    }
}
