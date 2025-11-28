using System;
using System.Buffers;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEditor;

[assembly: InternalsVisibleTo("BBBirder.Utils")]
[assembly: InternalsVisibleTo("BBBirder.Utils.Editor")]


namespace BBBirder
{
    /// <summary>
    /// Shared properties belonging to current module.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal static class ModuleProps<T>
    {
        public static readonly ArrayPool<T> ArrayPool = ArrayPool<T>.Create();

    }

#if UNITY_EDITOR && ODIN_INSPECTOR
    // Fix: ODIN_INSPECTOR define can still exists while Odin is not installed
    static class OdinDefineFixer
    {
        [InitializeOnLoadMethod]
        private static void ValidateOdinDefines()
        {
            const string ODIN_INSPECTOR = "ODIN_INSPECTOR";

            if (SessionState.GetBool(nameof(ValidateOdinDefines), false)) return;

            SessionState.SetBool(nameof(ValidateOdinDefines), true);

            Type odinType = Type.GetType("Sirenix.OdinInspector.ShowInInspectorAttribute"
                + ", Sirenix.OdinInspector.Attributes");

            if (odinType == null)
            {
                var group = EditorUserBuildSettings.selectedBuildTargetGroup;

                PlayerSettings.GetScriptingDefineSymbolsForGroup(group, out var defines);
                defines = defines.Where(d => d != ODIN_INSPECTOR).ToArray();
                PlayerSettings.SetScriptingDefineSymbolsForGroup(group, defines);
            }
        }
    }
#endif
}
