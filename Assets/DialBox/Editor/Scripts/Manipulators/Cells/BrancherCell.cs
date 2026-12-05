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

            //abstract dialNode must be defined polymorphically
            dialNode = new BrancherDialNode();
        }

        public override bool Validate(out string validationMessage)
        {
            //ensure in nodes have no other connections
            foreach(var inNode in dialNode.NodeInRefsRaw)
                if(inNode.NodeOutRefsRaw.Count > 1)
                {
                    validationMessage = "cells cannot stack on multiple nodes if stacked on splitter";
                    return false;
                }
            return base.Validate(out validationMessage);
        }

        public override void DrawNodeInpsector()
        {
            //throw new System.NotImplementedException();
            // data to be written to polynode...
        }
    }
}