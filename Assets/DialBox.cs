using System;
using UnityEngine;

namespace Westhouse.DialBox
{
    [CreateAssetMenu(fileName = "DialBox", menuName = "Scriptable Objects/DialBox")]
    public class DialBox : ScriptableObject
    {
        [SerializeField]
        public VisualNode[] vNodes;

        void OnEnable()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(this);
            #endif
        }
        public void Recompile()
        {
            throw new NotImplementedException();
            
        }
        /// <summary>
        /// updates and assigns node inputs and outputs to update the tree according to the current grid setup
        /// </summary>
        /// <param name="startNode"></param>
        /// <returns>The first actual node in the tree excluding start node</returns>
        public DialNode BuildNodeTree(VisualNode startNode)
        {
            return null;
        }
    }


    [Serializable]
    public class VisualNode
    {
        public Vector2Int gridIndex;
        public int span;
        public string name;

        [SerializeField]
        public DialNode dialNode;
    }

}
