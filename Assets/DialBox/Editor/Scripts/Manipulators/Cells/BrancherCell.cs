using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class BrancherCell : DiagCellManipulator
    {
        protected override bool IsStretchable() {return true;}
        
        protected override int DefaultSpan() {return 3;}

        private BrancherDialNode polyNode
        {get{
            return dialNode as BrancherDialNode;
        }}

        public BrancherCell(VisualElement target) : base(target)
        {
            Debug.LogWarning("Empty Cell was created, check if references are correct");

            //abstract dialNode must be defined polymorphically
            dialNode = new BrancherDialNode();
        }

        public override void DrawNodeInpsector()
        {
            //throw new System.NotImplementedException();
            // data to be written to polynode...
        }
    }
}