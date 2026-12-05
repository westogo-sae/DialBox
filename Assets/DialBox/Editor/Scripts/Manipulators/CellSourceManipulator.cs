using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class CellSourceManipulator : PointerManipulator
    {
        public DialNodeType nodeType {get; private set;}
        private DiagGridManipulator grid;
        public CellSourceManipulator(VisualElement target, DialNodeType type, DiagGridManipulator grid)
        {
            
            nodeType = type;
            //if(nodeType == DialNodeType.EMPTY) Debug.LogError("Could not find valid node type for "+target.name);
            this.grid = grid;
        }
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown);
        }


        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
        }



        private void OnPointerDown(PointerDownEvent evt)
        {
            //Create new cell of cellType
            DiagCellManipulator newCell = SpawnNewCellofThisType();

            Vector2 localPos = target.localBound.position;
            Vector2 worldPos = target.parent.LocalToWorld(localPos);
        
            newCell.forceDragFrom(evt, worldPos);

            VisualElement nestedCell = newCell.target.Children().First();
            // nestedCell.style.width = Length.Percent(100);
            // nestedCell.style.height = Length.Percent(100);
            grid.AddNewCell(newCell);
            //DialBoxEditor.active.

            evt.StopPropagation();
        }

        private DiagCellManipulator SpawnNewCellofThisType()
        {
            //duplicate the asset tree of the current source
            VisualElement newCell = DialBoxEditor.active.cellTreeAssetHash[nodeType].Instantiate();


            DiagCellManipulator manipulator = DiagCellManipulator.newCellOfType(newCell, nodeType);
            newCell.AddManipulator(manipulator);
            grid.target.Add(newCell);
            
            manipulator.Repaint();

            return manipulator;
        }

        
    }
}