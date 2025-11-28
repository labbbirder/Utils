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
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace BBBirder
{
    [CustomPropertyDrawer(typeof(OnChangeAttribute), true)]
    public class OnChangeDrawer : PropertyDrawer
    {
        PropertyField root;
        SerializedProperty property;
        OnChangeAttribute Attribute => attribute as OnChangeAttribute;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            this.property = property;
            this.root = new PropertyField(property);

            root.RegisterCallback<SerializedPropertyChangeEvent>(OnPropertyValueChanged);

            root.userData = property.boxedValue;
            return root;
        }

        static string GetParentPath(string unityPropertyPath)
        {

            if (unityPropertyPath.EndsWith(']'))
            {
                var i = unityPropertyPath.LastIndexOf(".Array.data[");
                return unityPropertyPath[..i];
            }
            else
            {
                var i = unityPropertyPath.LastIndexOf(".");
                if (i == -1) return "";

                return unityPropertyPath[..i];
            }
        }

        private object GetPropertyOwner()
        {
            var parentPropertyPath = GetParentPath(property.propertyPath);

            if (parentPropertyPath == "")
            {
                return property.serializedObject.targetObject;
            }
            else
            {
                while (property.serializedObject.FindProperty(parentPropertyPath).isArray)
                {
                    parentPropertyPath = GetParentPath(parentPropertyPath);
                    if (parentPropertyPath == "")
                    {
                        return property.serializedObject.targetObject;
                    }
                }

                return property.serializedObject.FindProperty(parentPropertyPath).boxedValue;
            }
        }

        void OnPropertyValueChanged(SerializedPropertyChangeEvent e)
        {
            EditorApplication.delayCall -= InvokeCallback;
            EditorApplication.delayCall += InvokeCallback;
        }

        void InvokeCallback()
        {
            const BindingFlags DeclaredMembersFlags = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

            if (root.panel == null) return;
            if (string.IsNullOrEmpty(root.bindingPath)) return;

            var target = GetPropertyOwner();
            var newValue = property.boxedValue;
            var prevValue = root.userData;
            root.userData = newValue;

            MethodInfo method = null;
            for (var baseType = target.GetType(); baseType != null; baseType = baseType.BaseType)
            {
                method = baseType.GetMethod(Attribute.CallbackName, DeclaredMembersFlags);
                if (method != null)
                {
                    break;
                }
            }

            if (method == null)
            {
                Debug.LogWarning($"method `{Attribute.CallbackName}` not found");
                return;
            }

            var parameters = method.GetParameters();
            var args = new List<object>();
            if (parameters.Length >= 1)
            {
                args.Add(newValue);
            }

            if (parameters.Length >= 2)
            {
                args.Add(prevValue);
            }

            if (parameters.Length >= 3)
            {
                Debug.LogWarning($"method {method.Name} has more than 2 parameters");
                return;
            }

            if (method.IsStatic)
            {
                method.Invoke(null, args.ToArray());
            }
            else
            {
                method.Invoke(target, args.ToArray());
            }
        }
    }
}
