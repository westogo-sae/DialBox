using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace Westhouse.DialBox.EditorTools
{
    [CustomEditor(typeof(DialBox))]
    public class DialBoxInspector : Editor
    {
        bool showLocaliserTools;
        bool confirmDeletion;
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

            if(dialBox.localiser != null)
            {
                showLocaliserTools = EditorGUILayout.Foldout(showLocaliserTools, "Localiser Utility");

                if(showLocaliserTools)
                {
                    GUILayout.Space(5);
                    if(GUILayout.Button("Clean & Populate"))
                    {
                        UpdateLocaliserReferences(dialBox);
                    }
                    GUILayout.Space(5);
                    if(confirmDeletion)
                    {
                        GUILayout.BeginHorizontal();
                        if(GUILayout.Button("Cancel")) confirmDeletion = false;
                        if(GUILayout.Button("Purge"))
                        {
                            dialBox.localiser.Purge();
                        }
                        GUILayout.EndHorizontal();
                        GUILayout.Label("Are you Sure?");
                    }else
                    {
                        if(GUILayout.Button("Purge Localiser Data")) confirmDeletion = true;
                    }
                }
            }
        }

        private void UpdateLocaliserReferences(DialBox dialbox)
        {
            List<string> dialContent = new();
            List<string> dialOptions = new();
            List<string> charNames = new();

            foreach(var node in dialbox.vNodes)
            {
                switch(node.dialNode.GetType())
                {
                    case DialNodeType.DIALOGUE:
                        DialogueDialNode dNode = node.dialNode as DialogueDialNode;
                        dialContent.Add(dNode.content);
                        if(dNode.HasOptionPrompts)
                        {
                            foreach(var option in dNode.optionPrompts)
                                dialOptions.Add(option);
                        }
                    break;
                    case DialNodeType.CHARACTER:
                        charNames.Add((node.dialNode as CharacterDialNode).character.name);
                    break;
                        
                }
            }

            dialbox.localiser.Clean(dialContent.ToArray(), dialOptions.ToArray(), charNames.ToArray());
            dialbox.localiser.Populate(dialContent.ToArray(), dialOptions.ToArray(), charNames.ToArray());
        }
    }
}