using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Westhouse.DialBox.EditorTools
    {
    //[CreateAssetMenu(fileName = "VisualNodeReferencer", menuName = "Scriptable Objects/VisualNodeReferencer")]
    public class VisualNodeReferencer : ScriptableObject
    {
        [SerializeField]
        private vNodeDataCollection[] dataCollections;
        public DialNodeType[] includeInDrawer;
        public Dictionary<DialNodeType, VisualTreeAsset> vNodeCollectionHash;

        public void AssembleHash()
        {
            vNodeCollectionHash = new();
            foreach(var col in dataCollections)
            {
                vNodeCollectionHash.Add(col.type, col.UXMLAsset);
            }
        }
    }

    [System.Serializable]
    public struct vNodeDataCollection
    {
        public DialNodeType type;
        public VisualTreeAsset UXMLAsset;
    }
}