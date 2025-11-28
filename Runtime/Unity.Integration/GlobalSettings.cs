/*****************************************************************************

MIT License

Copyright (c) 2025 bbbirder(labbbirder)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

*****************************************************************************/
#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

using System.IO;
using System.Reflection;
using UnityEngine;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BBBirder
{
    interface IGlobalSettings
    {
        void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload);
        void OnCreateInstance();
    }

    /// <summary>
    /// 全局配置类。提供Instance静态属性，并且，自动在工程目录下生成一个资源文件(默认位于Assets/Resources，可自定义路径)。<br/>
    /// Base type for global setting asset. Providing `Instance` property, 
    /// meanwhile, generating a corresponding asset file, located at Assets/Resources by default, in Project;
    /// <example>
    /// <code>
    /// <![CDATA[
    /// public class Foo: GlobalSettings<Foo>
    /// {
    ///     /* Will be created at Assets/Resources/Foo.asset by default without the following overriding*/
    ///     // protected override string SavePath => "Assets/my-foo-settings.asset"; // override default save path
    ///     // protected override string SavePath => "ProjectSettings/my-foo-settings.asset"; // save as project setting
    ///     // protected override string SavePath => "Temp/my-foo-settings.asset"; // save as session-temporary setting
    ///     // protected override string SavePath => "Library/my-foo-settings.asset"; // save as long-term-temporary setting
    /// }
    /// ]]>
    /// </code>
    /// </example>
    /// </summary>
    public abstract class GlobalSettings<T> : ScriptableObject, IGlobalSettings where T : GlobalSettings<T>
    {
        protected virtual string SavePath => "Assets/Resources/" + typeof(T).Name + ".asset";
        static GlobalSettings()
        {

        }

        private static T _instance;
        public static T Instance
        {
            get
            {
#if UNITY_EDITOR
                string savePath = default;
                bool inAssets = false;

                if (_instance && inAssets && !EditorUtility.IsPersistent(_instance))
                {
                    Debug.LogWarning($"Instance of GlobalSetting<{typeof(T).Name}> seems to be assigned with a runtime object");
                    return _instance;
                }

                if (_instance) return _instance;

                if (!_instance)
                {
                    savePath = (RuntimeHelpers.GetUninitializedObject(typeof(T)) as T).SavePath;
                    inAssets = savePath.StartsWith("Assets/") || savePath.StartsWith("Assets\\");
                    if (inAssets)
                    {
                        _instance = Resources.FindObjectsOfTypeAll<T>().FirstOrDefault(EditorUtility.IsPersistent);
                    }
                    else
                    {
                        _instance = Resources.FindObjectsOfTypeAll<T>().FirstOrDefault();
                    }
                }

                if (!_instance)
                {
                    _instance = inAssets
                        ? AssetDatabase.LoadAssetAtPath<T>(savePath)
                        : InternalEditorUtility.LoadSerializedFileAndForget(savePath).FirstOrDefault() as T
                        ;
                }

                if (!_instance)
                {
                    if (File.Exists(savePath))
                    {
                        Debug.LogError($"Reject to create GlobalSetting<{typeof(T).Name}> instance for there is already one on disk: {savePath}");
                        return null;
                    }

                    string directoryName = Path.GetDirectoryName(savePath);
                    if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
                    {
                        Directory.CreateDirectory(directoryName);
                    }

                    var candidateInstance = CreateInstance<T>();
                    candidateInstance.name = typeof(T).Name;
                    candidateInstance.OnCreateInstance();

                    InternalEditorUtility.SaveToSerializedFileAndForget(new[] { candidateInstance }, savePath, true);
                    var validatorInstance = InternalEditorUtility.LoadSerializedFileAndForget(savePath).FirstOrDefault() as T;

                    if (!validatorInstance)
                    {
                        DestroyImmediate(candidateInstance);
                        File.Delete(savePath);

                        Debug.LogError($"Can not write GlobalSetting<{typeof(T).Name}> instance to disk. Make sure the script file is named \"{typeof(T).Name}.cs\"");
                        return _instance = null;
                    }
                    else
                    {
                        DestroyImmediate(validatorInstance);
                        if (inAssets)
                        {
                            AssetDatabase.CreateAsset(candidateInstance, savePath);
                        }
                        else
                        {
                            InternalEditorUtility.SaveToSerializedFileAndForget(new[] { candidateInstance }, savePath, true);
                        }
                    }

                    _instance = candidateInstance;
                }
#else
                if (!_instance)
                {
                    _instance = Resources.Load<T>(typeof(T).Name);
                }

                if (!_instance)
                {
                    Debug.LogError($"No config manager found. Please ensure there is one under Resources folder with name '{typeof(T).Name}'.");
                }
#endif

                return _instance;
            }
        }

        protected virtual void OnEnable()
        {
            if (!_instance) _instance = this as T;
        }

        protected virtual void OnDisable()
        {
            if (ReferenceEquals(_instance, this))
            {
                _instance = null;
            }
        }

        protected virtual void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
        {

        }
        protected virtual void OnCreateInstance()
        {

        }

        public virtual void SaveToDisk()
        {
#if UNITY_EDITOR
            var inAssets = SavePath.StartsWith("Assets/") || SavePath.StartsWith("Assets\\");

            if (inAssets)
            {
                EditorUtility.SetDirty(this);
                AssetDatabase.SaveAssetIfDirty(this);
            }
            else
            {
                InternalEditorUtility.SaveToSerializedFileAndForget(new[] { this }, SavePath, true);
            }
#endif
        }

        void IGlobalSettings.OnCreateInstance()
        {
            OnCreateInstance();
        }

        void IGlobalSettings.OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
        {
            OnPostprocessAllAssets(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths, didDomainReload);
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// Ensure an instance on proper timing.<br/>
    /// <see cref="https://docs.unity3d.com/ScriptReference/InitializeOnLoadAttribute.html"/>
    /// </summary>
    class GlobalSettingsAssetProcessor : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
        {
            foreach (var subtype in TypeCache.GetTypesDerivedFrom<IGlobalSettings>())
            {
                if (subtype.IsAbstract || subtype.IsInterface || subtype.IsGenericType) continue;

                var setting = subtype.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy)?.GetValue(null) as IGlobalSettings;
                setting?.OnPostprocessAllAssets(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths, didDomainReload);
                // RuntimeHelpers.RunClassConstructor(subtype.TypeHandle); // T .cctor() may be invoked prior to GlobalSettings<T> .cctor(), so this is not reliable.
            }
        }
    }
#endif

}
