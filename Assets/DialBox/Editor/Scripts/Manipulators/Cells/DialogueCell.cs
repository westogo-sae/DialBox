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

        public DialogueCell(VisualElement target ) : base(target)
        {
            Debug.LogWarning("Empty Cell was created, check if references are correct");

            //abstract dialNode must be defined polymorphically
            dialNode = new DialogueDialNode();
        }

        public override void DrawNodeInpsector()
        {
            //throw new System.NotImplementedException();
            // data to be written to polynode...
        }
    }
}