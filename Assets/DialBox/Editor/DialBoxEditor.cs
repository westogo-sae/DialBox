using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public class DialBoxEditor : EditorWindow
    {
        [SerializeField] private VisualTreeAsset VisualTreeAsset = default;
        //[SerializeField] private VisualTreeAsset cellTreeAsset = default;
        [SerializeField] private VisualNodeReferencer vNodeReferencer;

        public Dictionary<DialNodeType, VisualTreeAsset> cellTreeAssetHash {get {return vNodeReferencer.vNodeCollectionHash;}}

        Dictionary<int, List<VisualNode>> rowNodeHash; // a hash storing the nodes per row in horizontal order


        public static DialBoxEditor active;

        public DiagGridManipulator grid {get; private set;}
        public DialBox activeDialBox;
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
            // List<VisualNode> newNodes = new();
            // foreach(var cell in grid.cells)
            // {
            //     newNodes.Add(cell.WriteToNode());
            // }
            // activeDialBox.vNodes = newNodes.ToArray();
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

        public void CompileDialBoxNodes()
        {
            ///seperate nodes into rows
            // foreach(var vNode in )
            /// foreach node in row check if there is a node below any occupied indexes in the next row
            /// ensure no duplicates of nodes are added
            /// pass through / ignore buffers / portals
            
        }
        public void Load(DialBox dialBox)
        {
            activeDialBox = dialBox;
            rowNodeHash = new();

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
                    //cellManipulator.ReadFromNode(node);
                    cellManipulator.LoadNode(node);
                    
                    grid.cells.Add(cellManipulator);
                    grid.target.Add(cellElement);

                    HashNodeInRow(node.gridIndex.y, node);
                    
                }
            
            Recenter(); 
            //grid.Repaint();
        }

        private void HashNodeInRow(int row, VisualNode newNode)
        {
            if(!rowNodeHash.ContainsKey(row))
                rowNodeHash.Add(row, new());

            List<VisualNode> nodeRow = rowNodeHash[row];
            //insert in horizontal order
            AddNodeInHorizontalOrder(newNode, nodeRow);
        }

        public void UpdateNodeRowHash(VisualNode vNode, Vector2Int oldIndex, Vector2Int newIndex, bool hasOldIndex = true)
        {
            //remove from nodeRowHash
            if(hasOldIndex)
                rowNodeHash[oldIndex.y].Remove(vNode);

            // ReAdd To hash in new Row
            HashNodeInRow(newIndex.y, vNode); // also orders nodes correctly
        }

        public void UpdateNodeReferences(VisualNode vNode)
        {
            //remove active references on other nodes and self
            if(vNode.dialNode.nodesIn != null)
            {
                foreach(var inNode in vNode.dialNode.nodesIn)
                {
                    if(inNode.nodesOut != null)
                        inNode.nodesOut.Remove(vNode.dialNode);
                }
            }
            vNode.dialNode.nodesIn = new();

            if(vNode.dialNode.nodesOut != null)
            {
                foreach(var outNode in vNode.dialNode.nodesOut)
                {
                    if(outNode.nodesIn != null)
                        outNode.nodesIn.Remove(vNode.dialNode);
                }
            }
            vNode.dialNode.nodesOut = new();

            //Search and update references to new node and reensure order of new nodes
            foreach(var newNode in SearchRowSpan(vNode.gridIndex.y-1, vNode.gridIndex.x, vNode.gridIndex.x + vNode.span)) // search above
            {
                //new nodes need to re-search to ensure node order
                newNode.dialNode.nodesOut = new();
                foreach(var reNode in SearchRowSpan(vNode.gridIndex.y, newNode.gridIndex.x, newNode.gridIndex.x + newNode.span))
                {
                    newNode.dialNode.nodesOut.Add(reNode.dialNode);
                }
                vNode.dialNode.nodesIn.Add(newNode.dialNode);
            }

            foreach(var newNode in SearchRowSpan(vNode.gridIndex.y+1, vNode.gridIndex.x, vNode.gridIndex.x + vNode.span)) // search below
            {
                //new nodes need to re-search to ensure node order
                newNode.dialNode.nodesIn = new();
                foreach(var reNode in SearchRowSpan(vNode.gridIndex.y, newNode.gridIndex.x, newNode.gridIndex.x + newNode.span))
                {
                    newNode.dialNode.nodesIn.Add(reNode.dialNode);
                }
                vNode.dialNode.nodesOut.Add(newNode.dialNode);
            }

        }

        private List<VisualNode> SearchRowSpan(int row, int spanStart, int spanEnd)
        {
            List<VisualNode> vNodes = new();
            if(!rowNodeHash.ContainsKey(row)) return vNodes;

            foreach(var newNode in rowNodeHash[row])
            {
                //if the node has any point contained in the span
                if(newNode.gridIndex.x < spanEnd && newNode.gridIndex.x + newNode.span > spanStart)
                    vNodes.Add(newNode); // already in order
            }
            return vNodes;
        }

        private void AddNodeInHorizontalOrder(VisualNode vNode, List<VisualNode> list)
        {
            for(int i = 0; i < list.Count; i++)
            {
                if(vNode.gridIndex.x < list[i].gridIndex.x)
                {
                    list.Insert(i, vNode);
                    return;
                }
               
            } //if largest
            list.Add(vNode);
            return;
        }

    }

}
