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
using System.IO;
using Scriban;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BBBirder
{
    [CustomEditor(typeof(ScribanAsset))]
    class ScribanAssetEditor : Editor
    {
        ScribanAsset Target => target as ScribanAsset;
        public override VisualElement CreateInspectorGUI()
        {
            return new Label(Target?.text);
        }
    }

    public class ScribanAsset : ScriptableObject
    {
        [SerializeField] private string innerText;
        [NonSerialized] private string parsedText;
        [NonSerialized] private Template template;

        public string text => innerText;

        internal void Initialize(string text)
        {
            this.innerText = text;
            template = null;
        }

        public string Render(object model)
        {
            if (!ReferenceEquals(innerText, parsedText))
            {
                parsedText = innerText;
                template = Template.Parse(innerText);
            }

            return template?.Render(model);
        }

        public void WriteToFile(string outputPath, object model)
        {
            File.WriteAllText(outputPath, Render(model));
        }
    }
}
