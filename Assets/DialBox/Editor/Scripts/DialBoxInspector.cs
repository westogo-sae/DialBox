using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Westhouse.DialBox.EditorTools
{
    [CustomEditor(typeof(DialBox))]
    public class DialBoxInspector : Editor
    {
        bool showLocaliserTools;
        public override void OnInspectorGUI()
        {   
            DialBox dialBox = target as DialBox;

            if(GUILayout.Button("Open In Editor", GUILayout.Height(200), GUILayout.ExpandWidth(true)))
            {
                DialBoxEditor wnd = EditorWindow.GetWindow<DialBoxEditor>();
                wnd.titleContent = new GUIContent(target.name);
                wnd.Load(dialBox);
            }

            GUILayout.Space(5);
            Texture2D whiteBar = new Texture2D(1024, 8);
            GUILayout.Box(whiteBar, GUILayout.Height(10), GUILayout.ExpandWidth(true));
            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Use Localiser");
            dialBox.useLocaliser = EditorGUILayout.Toggle(dialBox.useLocaliser);
            if(!dialBox.useLocaliser) dialBox.localiser = null; // unset if not using
            GUILayout.EndHorizontal();

            if(dialBox.useLocaliser)
            {
                dialBox.localiser = (Localiser)EditorGUILayout.ObjectField("localiser", dialBox.localiser, typeof(Localiser), false);
            }

            showLocaliserTools = EditorGUILayout.Foldout(showLocaliserTools, "Localiser Utility");

            //if(showLocaliserTools)
        }
    }
}