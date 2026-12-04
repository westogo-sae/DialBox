using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox
{

    public class DialBoxEditor : EditorWindow
    {
        [SerializeField] private VisualTreeAsset VisualTreeAsset = default;
        //[SerializeField] private VisualTreeAsset cellTreeAsset = default;
        [SerializeField] private VisualNodeReferencer vNodeReferencer;

        public Dictionary<DialNodeType, VisualTreeAsset> cellTreeAssetHash {get {return vNodeReferencer.vNodeCollectionHash;}}

        public static DialBoxEditor active;

        public DiagGridManipulator grid {get; private set;}
        private DialBox activeDialBox;
        public DiagCellManipulator selectedCell;
        //private fileDialogue
        public void CreateGUI()
        {
            active = this;
            Debug.Log("bah");

            //assemble Visual node uxml references
            vNodeReferencer.AssembleHash();
            // Each editor window contains a root VisualElement object
            VisualElement root = rootVisualElement;

            // Instantiate UXML
            VisualElement labelFromUXML = VisualTreeAsset.Instantiate();
            root.Add(labelFromUXML);


            // Generate Grid
            VisualElement gridElement = root.Query(name: "grid");
            grid = new DiagGridManipulator(gridElement);
            gridElement.AddManipulator(grid);

            grid.Repaint();

            GenerateCellSources(root.Q<VisualElement>("cell-drawer"));

            BindButtons(root);

            root.Q<IMGUIContainer>("inpsector-gui").onGUIHandler += OnDrawInpsector;
        }

        private void OnDrawInpsector()
        {
            if(selectedCell == null) return;
            
            selectedCell.DrawNodeInpsector();

        }

        private void BindButtons(VisualElement root)
        {
            (root.Q(name:"save") as Button).clicked += Save;
            (root.Q(name:"recenter") as Button).clicked += Recenter;
        }


        private void GenerateCellSources(VisualElement container)
        {
            

            foreach(DialNodeType type in vNodeReferencer.includeInDrawer)
            {
                //DialNodeType type = col.type;
                VisualElement source = cellTreeAssetHash[type].Instantiate();
                source.AddToClassList("cell-source"); // not required anymore
                
                CellSourceManipulator sourceManipulator= new CellSourceManipulator(source, type, grid); 
                source.AddManipulator(sourceManipulator);
                
                container.Add(source);
            }
        }

        public void Save()
        {
            List<VisualNode> newNodes = new();
            foreach(var cell in grid.cells)
            {
                newNodes.Add(cell.WriteToNode());
            }
            activeDialBox.vNodes = newNodes.ToArray();
        }

        public void Recenter()
        {
            // if(grid.cells.Count <= 0) return;

            // //centers on the highest cell in the dialBox
            // Vector2Int highestCell = new Vector2Int(0, int.MaxValue);
            // foreach(var cell in grid.cells)
            // {
            //     if(cell.gridIndex.y < highestCell.y) highestCell = cell.gridIndex;
            // }

            // foreach (var cell in grid.cells)
            // {
            //     cell.gridIndex -= highestCell;
            // }
            if(float.IsNaN(grid.target.localBound.size.x))
                grid.offset = 0.35f * position.size / grid.scale;
            else
                grid.offset = 0.5f * grid.target.localBound.size / grid.scale;
            
            grid.Repaint();
        }

        public void Compile()
        {
            //activeDialBox.Recompile();

            ///seperate nodes into rows
            /// 
            /// foreach node in row check if there is a node below any occupied indexes in the next row
            /// ensure no duplicates of nodes are added
            /// 
        }
        public void Load(DialBox dialBox)
        {
            activeDialBox = dialBox;

            foreach(var cell in grid.cells)
            {
                grid.target.Remove(cell.target); // remove all old cell;
            }
            grid.cells = new();

            if(dialBox.vNodes != null)
                foreach(var node in dialBox.vNodes)
                {
                    VisualTreeAsset nodeUXML = cellTreeAssetHash[node.dialNode.Type()];
                    VisualElement cellElement = nodeUXML.Instantiate();


                    DiagCellManipulator cellManipulator = DiagCellManipulator.newCellOfType(cellElement, node.dialNode.Type());
                    cellManipulator.ReadFromNode(node);
                    
                    grid.cells.Add(cellManipulator);
                    grid.target.Add(cellElement);
                    
                }
            
            Recenter(); 
            //grid.Repaint();
        }

    }

}
