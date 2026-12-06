using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Westhouse.DialBox.EditorTools
{

    [CustomEditor(typeof(Localiser))]
    public class LocaliserInspector : Editor {

        bool showDialContent;
        bool showDialOptions;
        bool showCharNames;
        public override void OnInspectorGUI() { // Fuck my life :P
            
            Localiser localiser = target as Localiser;
            int containsCount = 0;

            if(localiser.dialogueContentBank != null && localiser.dialogueContentBank.Count > 0)
            {
                containsCount++;
                showDialContent = EditorGUILayout.Foldout(showDialContent, "Dialogue Content Bank");
                if(showDialContent)
                {
                    string[] keys = localiser.dialogueContentBank.Keys.ToArray();
                    foreach(string key in keys)
                    {
                        GUILayout.Space(5);
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(key);
                        localiser.dialogueContentBank[key] = GUILayout.TextArea(localiser.dialogueContentBank[key]);
                        GUILayout.EndHorizontal();
                    }
                }

                DrawLine();
            }

            if(localiser.dialogueOptionsBank != null && localiser.dialogueOptionsBank.Count > 0)
            {
                containsCount++;
                showDialOptions = EditorGUILayout.Foldout(showDialOptions, "Dialogue Options Bank");
                if(showDialOptions)
                {
                    string[] keys = localiser.dialogueOptionsBank.Keys.ToArray();
                    foreach(string key in keys)
                    {
                        GUILayout.Space(5);
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(key);
                        localiser.dialogueOptionsBank[key] = GUILayout.TextArea(localiser.dialogueOptionsBank[key]);
                        GUILayout.EndHorizontal();
                    }
                }
                
                DrawLine();
            }
            

            if(localiser.characterNameBank != null && localiser.characterNameBank.Count > 0)
            {
                containsCount++;
                showCharNames = EditorGUILayout.Foldout(showCharNames, "Dialogue Content Bank");
                if(showCharNames)
                {
                    string[] keys = localiser.characterNameBank.Keys.ToArray();
                    foreach(string key in keys)
                    {
                        GUILayout.Space(5);
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(key);
                        localiser.characterNameBank[key] = GUILayout.TextArea(localiser.characterNameBank[key]);
                        GUILayout.EndHorizontal();
                    }
                }

                DrawLine();
            }

            if(containsCount <= 0) GUILayout.Label("Localiser Not initiallised. Populate using any Dialbox");
            else localiser.SaveHashes();
            
        }

        private void DrawLine()
        {
            
            GUILayout.Space(5);
            Texture2D whiteBar = new Texture2D(1024, 8);
            GUILayout.Box(whiteBar, GUILayout.Height(10), GUILayout.ExpandWidth(true));
            GUILayout.Space(5);
        }

    }
}
