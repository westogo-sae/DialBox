using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class CharacterCell : DiagCellManipulator
    {
        protected override bool IsStretchable() {return false;}
        
        protected override int DefaultSpan() {return 1;}

        private CharacterDialNode polyNode
        {get{
            return dialNode as CharacterDialNode;
        }}

        private Label displayLabel;

        public CharacterCell(VisualElement target) : base(target)
        {

            //abstract dialNode must be defined polymorphically
            dialNode = new CharacterDialNode();

            dialNode.label = "NO CHAR";
            displayLabel = target.Q<Label>("label");
        }
        public override void LoadNode(VisualNode vNode)
        {
            base.LoadNode(vNode);
            displayLabel.text = polyNode.label;
        }

        public override bool Validate(out string validationMessage)
        {
            if(polyNode.character == null)
            {
                validationMessage = "character Node does not have a character set!";
                return false;
            }
            return base.Validate(out validationMessage);
        }

        public override void DrawNodeInpsector()
        {
            //throw new System.NotImplementedException();
            // data to be written to polynode...


            polyNode.character = (DialCharacter)EditorGUILayout.ObjectField(polyNode.character, typeof(DialCharacter), false);

            if(polyNode.character != null)
                polyNode.label = polyNode.character.characterName;
            displayLabel.text = polyNode.label;

            if(polyNode.character == null) return;

            //Do Dropdown for operation
            string[] dropDownStrings = new string[5]{"SPEAK","SHOW","HIDE","MOVE","EXPRESS"};
            polyNode.operation = (CharacterDialNode.Operation)EditorGUILayout.Popup((int)polyNode.operation, dropDownStrings);

            switch(polyNode.operation)
            {
                case CharacterDialNode.Operation.SPEAK:
                    polyNode.setActive = false; // cheeky I know
                    SetAsActiveToggle(true);
                break;
                case CharacterDialNode.Operation.SHOW:
                    polyNode.slotID = SetAsSlotID(polyNode.slotID);
                    UseExpressionDropdown();
                    polyNode.setActive = SetAsActiveToggle(polyNode.setActive);
                break;
                case CharacterDialNode.Operation.HIDE:
                    polyNode.setActive = false;
                    SetAsActiveToggle(false);
                break;
                case CharacterDialNode.Operation.MOVE:
                    polyNode.slotID = SetAsSlotID(polyNode.slotID);
                    polyNode.setActive = SetAsActiveToggle(polyNode.setActive);
                break;
                case CharacterDialNode.Operation.EXPRESS:
                    UseExpressionDropdown();
                    polyNode.setActive = SetAsActiveToggle(polyNode.setActive);
                break;
            }
        }

        private int SetAsSlotID(int value)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Slot ID");
            int valueOut = EditorGUILayout.IntField(value);
            GUILayout.EndHorizontal();
            return valueOut;
        }

        private bool SetAsActiveToggle(bool value)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Set As Speaker");
            bool valueOut = EditorGUILayout.Toggle(value);
            GUILayout.EndHorizontal();
            return valueOut;
        }

        private void UseExpressionDropdown()
        {
            string[] dropDownStrings = new string[polyNode.character.ExpressionCount];
            for(int i = 0; i < dropDownStrings.Length; i++)
                dropDownStrings[i] = polyNode.character.GetExpression(i).name;
            
            GUILayout.BeginHorizontal();
            GUILayout.Label("Expression");
            polyNode.expressionID = EditorGUILayout.Popup(polyNode.expressionID, dropDownStrings);
            GUILayout.EndHorizontal();
        }
    }
}