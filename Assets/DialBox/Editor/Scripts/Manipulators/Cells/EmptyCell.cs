using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class EmptyCell : DiagCellManipulator
    {
        protected override bool IsStretchable() {return true;}
        
        protected override int DefaultSpan() {return 1;}
        private static int cellCount = 1;

        private EmptyDialNode polyNode
        {get{
            return dialNode as EmptyDialNode;
        }}

        public EmptyCell(VisualElement target) : base(target)
        {
            Debug.LogWarning("Empty Cell was created, check if references are correct");

            //abstract dialNode must be defined polymorphically
            dialNode = new EmptyDialNode();

            name = "Empty Cell "+ cellCount;
            cellCount++;
        }

        public override void DrawNodeInpsector()
        {
            GUILayout.Label(name);
            GUILayout.Space(10);
            GUILayout.Label("Please check references");
        }
    }
}