using System;
using UnityEngine;

namespace Westhouse.DialBox
{
    [Serializable]
    public class DialNode
    {
        public virtual DialNodeType Type() {return 0;} // default to empty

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
    }
    
    [Serializable]
    public class EmptyDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.EMPTY;}
    }
    public class StartDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.START;}
    }
    public class DialogueDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.DIALOGUE;}
    }
    public class BrancherDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.BRANCHER;}
    }
    public class BufferDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.BUFFER;}
    }
    public class CharacterDialNode : DialNode
    {
        public override DialNodeType Type() {return DialNodeType.CHARACTER;}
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
