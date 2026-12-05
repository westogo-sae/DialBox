using System;
using System.Collections.Generic;
using UnityEngine;

namespace Westhouse.DialBox
{
    [Serializable]
    public class DialNode
    {
        public DialNode()
        {
            nodesIn = new();
            nodesOut = new();
        }

        //user Tools
        public virtual DialNodeType Type() {return 0;} // default to empty


        //private Data
        [SerializeReference] private List<DialNode> nodesIn;
        [SerializeReference] private List<DialNode> nodesOut;

        

        //Dev Tools
        public static DialNodeType NameToType(string name)
        {
            switch(name.ToLower())
            {
                default: return DialNodeType.EMPTY;
                case "start": return DialNodeType.START;
                case "dialogue": return DialNodeType.DIALOGUE;
                case "brancher": return DialNodeType.BRANCHER;
                case "buffer": return DialNodeType.BUFFER;
                case "character": return DialNodeType.CHARACTER;

            }
        }

        public readonly bool buffer = false;

        /// <summary>
        /// Raw Node Reference Data, Use at your own Risk
        /// </summary>
        public List<DialNode> NodeInRefsRaw {get {return nodesIn;} set { nodesIn = value;}}
        public List<DialNode> NodeOutRefsRaw {get {return nodesOut;} set { nodesOut = value;}}
    }
    
    [Serializable]
    public class EmptyDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.EMPTY;}
    }
    [Serializable]
    public class StartDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.START;}
    }
    [Serializable]
    public class DialogueDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.DIALOGUE;}
        public string content;
    }
    [Serializable]
    public class BrancherDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.BRANCHER;}
    }
    [Serializable]
    public class BufferDialNode : DialNode
    {
        public readonly new bool buffer = true;
        public override DialNodeType Type() {return DialNodeType.BUFFER;}
    }
    [Serializable]
    public class CharacterDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.CHARACTER;}
        //character SO?
    }
    

    public enum DialNodeType
    {
        EMPTY,
        START,
        DIALOGUE,
        BRANCHER,
        BUFFER,
        CHARACTER,
    }

}
