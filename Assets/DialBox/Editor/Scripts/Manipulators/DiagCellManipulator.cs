using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
{

    public abstract class DiagCellManipulator : PointerManipulator
    {
        protected abstract bool IsStretchable();

        protected abstract int DefaultSpan();
        public abstract void DrawNodeInpsector();

        DiagGridManipulator grid;

        public VisualNode visualNode {get; protected set;}
        protected DialNode dialNode {get {return visualNode.dialNode;} set {visualNode.dialNode = value;}}
        public Vector2Int gridIndex {get {return visualNode.gridIndex;} set {visualNode.gridIndex = value;}}
        public int span {get {return visualNode.span;} set {visualNode.span = value;}}
        public string name  {get {return visualNode.name;} set {visualNode.name = value;}}

        bool hasIndex;
        protected bool frozen = false;
    
        public DiagCellManipulator(VisualElement target)
        {
            this.target = target;
            this.grid = DialBoxEditor.active.grid;

            visualNode = new();
            span = DefaultSpan();

            target.AddToClassList("cell");
        }


        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp);
            target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);

        }


        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp);
            target.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            target.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        }

        bool dragging;
        bool stretching;
        public void forceDragFrom(PointerDownEvent evt, Vector2 origin) 
        { 
            OnPointerDown(evt);
            elementStartPos = origin;

            //update Position
            Vector2 newPos = target.parent.WorldToLocal(origin);

            target.style.left = newPos.x;
            target.style.top = newPos.y;
        }
        Vector2 pointerStartPos;
        Vector2 elementStartPos;
        [SerializeField] int buttonID = 0;

        private void OnPointerDown(PointerDownEvent evt)
        {
            { // Drag and Drop func

                if(evt.button != buttonID)
                return;

                grid.SetCellAsSelected(this);

                if(frozen) return;
                //switch to absolute
                target.style.position = Position.Absolute;

                pointerStartPos = evt.position;
                elementStartPos = target.worldBound.position;

                if(IsStretchable() && IsMouseOnRightEdge(pointerStartPos, target.worldBound, 20))
                    stretching = true;
                else
                    dragging = true;

                target.BringToFront();

                //ensures callbacks still occur when pointer is out of bounds;
                target.CapturePointer(evt.pointerId);


                //prevents event trickle down
                evt.StopPropagation();
            }
        }
        // tolerance in local scale
        private bool IsMouseOnRightEdge(Vector2 mousePos, Rect bounds, float tolerance)
        {
            return mousePos.x > bounds.max.x - tolerance * grid.scale; // only testing right side
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            { // Drag and Drop func
            
                if(!(dragging || stretching) || !target.HasPointerCapture(evt.pointerId)) return;

                target.ReleasePointer(evt.pointerId);

                //prevents event trickle down
                evt.StopPropagation();
            }

        }
        private void OnPointerMove(PointerMoveEvent evt)
        {
            { // Drag and Drop func
            
                if(!target.HasPointerCapture(evt.pointerId)) return;

                VisualElement parent = target.parent;
                if(parent == null) return;


                if(dragging)
                {
                    Vector2 pointerDelta = (Vector2)evt.position - pointerStartPos;
                    Vector2 newPos = parent.WorldToLocal(elementStartPos + pointerDelta);

                    target.style.left = newPos.x;
                    target.style.top = newPos.y;

                }
                else if(stretching)
                {
                    // offset the position by half to center
                    Vector2 localmousePos = parent.WorldToLocal(evt.position + new Vector3(grid.cellWidth*0.5f, 0, 0));
                    int mouseGridColumn = grid.LocalToGrid(localmousePos).x;
                    int gridColumnDelta = mouseGridColumn - gridIndex.x;

                    if(gridColumnDelta >= 1) // non negative
                    {
                        //check if any columns on the way are occupied
                        bool occupied = false;
                        for(int i = span; i < gridColumnDelta; i++) // start at span to ignore self
                        {
                            Vector2Int checkIndex = new Vector2Int(gridIndex.x + i, gridIndex.y);
                            if(grid.IndexOccupied(checkIndex))
                            {
                                occupied = true;
                                break;
                            }
                        }


                        if(!occupied)
                        {
                            span = gridColumnDelta;
                            target.style.width = grid.cellWidth * span * grid.scale; // repaint width early
                            
                        }
                    }
                }

                //prevents event trickle down
                evt.StopPropagation();
            }
        }

        //called when pointer is released or lost
        private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            dragging = false;
            stretching = false;
            //snap to Position
            Vector2 centerPos = target.worldBound.position + new Vector2(grid.cellWidth, grid.cellHeight) * 0.5f * grid.scale;

            if(grid.InBounds(centerPos))
            {
                //snap to grid
                Vector2Int newIndex = grid.LocalToGrid(target.parent.WorldToLocal(centerPos));


                bool occupied = false; //test if any lanes in a spanning cell is occupied
                for(int i = 0; i < span; i++)
                    if(grid.IndexOccupied(newIndex + new Vector2Int(i, 0), this)) // ignore self
                        occupied = true;

                if(occupied) // ignore command
                {
                    if(!hasIndex) // delete if it has not been placed yet
                        DeleteCell();
                        
                }else
                {
                    DialBoxEditor.active.UpdateNodeRowHash(visualNode, gridIndex, newIndex, hasIndex);
                    
                    hasIndex = true;
                    gridIndex = newIndex;

                    DialBoxEditor.active.UpdateNodeReferences(visualNode);
                }

                Repaint();
            }else
                DeleteCell();
            
        }
        public void DeleteCell()
        {
            grid.cells.Remove(this);
            DialBoxEditor.active.activeDialBox.vNodes.Remove(visualNode);
            target.RemoveFromHierarchy();

            DialBoxEditor.active.RemoveFromRowHash(visualNode, gridIndex.y);
            DialBoxEditor.active.DisposeNodeReferences(visualNode);
        }

        public void Repaint()
        {

            Vector2 newPos = grid.GridToLocal(gridIndex);
            target.style.position = Position.Absolute;
            
            target.style.left = newPos.x - grid.cellWidth * 0.5f * grid.scale;
            target.style.top = newPos.y - grid.cellHeight * 0.5f * grid.scale;

            target.style.width = grid.cellWidth * span * grid.scale;
            target.style.height = grid.cellHeight * grid.scale;
        }

        // public virtual VisualNode WriteToNode()
        // {
        //     VisualNode vNode = new VisualNode();

        //     vNode.gridIndex = gridIndex;
        //     vNode.name = name;
        //     vNode.span = span;

        //     vNode.dialNode = dialNode; 

        //     return vNode;
        // }

        public virtual void LoadNode(VisualNode vNode)
        {
            //enures not accidentally deleted
            hasIndex = true;

            // gridIndex = vNode.gridIndex;
            // name = vNode.name;
            // span = vNode.span;
            // dialNode = vNode.dialNode;
            visualNode = vNode;
        }

        /// <summary>
        /// checks validation of cell
        /// </summary>
        /// <returns>false if a validation error occured</returns>
        public virtual bool Validate(out string validationMessage)
        {
            validationMessage = "No Error";
            return true;
        }


        public static DiagCellManipulator newCellOfType(VisualElement target, DialNodeType type)
        {
            switch(type)
            {
                default : return new EmptyCell(target);
                case  DialNodeType.START : return new StartCell(target);
                case  DialNodeType.DIALOGUE : return new DialogueCell(target);
                case  DialNodeType.BUFFER : return new BufferCell(target);
                case  DialNodeType.BRANCHER : return new BrancherCell(target);
                case  DialNodeType.CHARACTER : return new CharacterCell(target);
            }
        }
        
    }
}