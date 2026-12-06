using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class DialogueCell : DiagCellManipulator
    {
        protected override bool IsStretchable() {return true;}
        
        protected override int DefaultSpan() {return 1;}

        private DialogueDialNode polyNode
        {get{
            return dialNode as DialogueDialNode;
        }}

        private Label displayLabel;

        public DialogueCell(VisualElement target ) : base(target)
        {
            //abstract dialNode must be defined polymorphically
            dialNode = new DialogueDialNode();
            dialNode.label = "new Dialcell";
            displayLabel = target.Q<Label>("label");
        }

        public override void LoadNode(VisualNode vNode)
        {
            base.LoadNode(vNode);
            displayLabel.text = polyNode.label;
        }

        public override bool Validate(out string validationMessage)
        {
            //sneaky time to update prompt options less frequintly (I am artificially uninteligant)
            string[] tempstrs = polyNode.optionPrompts;
            polyNode.optionPrompts = new string[dialNode.NodeOutRefsRaw.Count];
            for(int i = 0; i < polyNode.optionPrompts.Length; i++)
            {
                if(tempstrs != null && i >= tempstrs.Length) break;
                
                polyNode.optionPrompts[i] = tempstrs[i];
            }
            // and tired...
            // so so tired

            return base.Validate(out validationMessage);
            
        }

        public override void DrawNodeInpsector()
        {

            polyNode.label = GUILayout.TextField(polyNode.label);
            displayLabel.text = polyNode.label;
            
            //Draw Label Editor
            GUILayout.Space(10);
            GUILayout.Label("Content");
            polyNode.content = GUILayout.TextArea(polyNode.content);

            GUILayout.Space(10);

            // Draw option prompt toggle
            polyNode.promptOptions = GUILayout.Toggle(polyNode.promptOptions, "Prompt Options");

            GUILayout.Space(5);

            //draw prompt editor if toggle enabled
            if(polyNode.promptOptions)
            {

                for(int i = 0; i < polyNode.optionPrompts.Length; i++)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(dialNode.NodeOutRefsRaw[i].label);
                    polyNode.optionPrompts[i] = GUILayout.TextField(polyNode.optionPrompts[i]);
                    GUILayout.EndHorizontal();
                }
            }
        }
    }
}