using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class StartCell : DiagCellManipulator
    {
        protected override bool IsStretchable() {return false;}
        
        protected override int DefaultSpan() {return 1;}

        private StartDialNode polyNode
        {get{
            return dialNode as StartDialNode;
        }}

        public StartCell(VisualElement target) : base(target)
        {
            //abstract dialNode must be defined polymorphically
            dialNode = new StartDialNode();
            frozen = true;
        }

        // public override void ReadFromNode(VisualNode vNode)
        // {
        //     base.ReadFromNode(vNode);
        // }

        public override void DrawNodeInpsector()
        {
            //throw new System.NotImplementedException();
            // data to be written to polynode...
            
             if(GUILayout.RepeatButton("Yes"))
            {
                GUILayout.Label("HelloWorld");
                Debug.Log("Buhhh");
            }
            GUILayout.Label("Goodbye world");
        }
    }
}