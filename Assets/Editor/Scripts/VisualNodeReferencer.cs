using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows.Speech;

namespace Westhouse.DialBox
    {
    [CreateAssetMenu(fileName = "VisualNodeReferencer", menuName = "Scriptable Objects/VisualNodeReferencer")]
    public class VisualNodeReferencer : ScriptableObject
    {
        [SerializeField]
        private vNodeDataCollection[] dataCollections;
        public vNodeDataCollection[] vNodeDataRaw {get {return dataCollections;}}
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