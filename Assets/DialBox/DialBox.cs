using System;
using System.Collections.Generic;
using UnityEngine;

namespace Westhouse.DialBox
{
    [CreateAssetMenu(fileName = "DialBox", menuName = "Scriptable Objects/DialBox")]
    public class DialBox : ScriptableObject
    {
        [SerializeField]
        public List<VisualNode> vNodes;
        public bool useLocaliser;
        public Localiser localiser;

        void OnDestroy()
        {
            Debug.Log("Destroyed");
        }

        void Reset() // initialize new Dialbox with a 0, 0 start node
        {
            VisualNode startNode = new VisualNode();
            startNode.gridIndex = new Vector2Int(0, 0);
            startNode.span = 1;
            startNode.name = "start";
            startNode.dialNode = new StartDialNode();

            vNodes = new(){startNode};
        }


        void OnEnable()
        {
            // #if UNITY_EDITOR
            //     UnityEditor.EditorUtility.SetDirty(this);
            // #endif
        }

    }
    //////////// It Can Be Assumed that vNodes[0] will always be the root node.


    [Serializable]
    public class VisualNode
    {
        public Vector2Int gridIndex;
        public int span;
        public string name;

        [SerializeReference]
        public DialNode dialNode;
    }

}
