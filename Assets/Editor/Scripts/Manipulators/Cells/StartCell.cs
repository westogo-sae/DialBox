using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox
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
        }

        public override void DrawNodeInpsector()
        {
            throw new System.NotImplementedException();
            // data to be written to polynode...
        }
    }
}