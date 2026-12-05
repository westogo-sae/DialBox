using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class BufferCell : DiagCellManipulator
    {
        protected override bool IsStretchable() {return false;}
        
        protected override int DefaultSpan() {return 1;}

        private BufferDialNode polyNode
        {get{
            return dialNode as BufferDialNode;
        }}

        public BufferCell(VisualElement target) : base(target)
        {
            Debug.LogWarning("Empty Cell was created, check if references are correct");

            //abstract dialNode must be defined polymorphically
            dialNode = new BufferDialNode();
        }

        public override void DrawNodeInpsector()
        {
            //throw new System.NotImplementedException();
            // data to be written to polynode...
        }
    }
}