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
        public new virtual DialNodeType GetType() {return 0;} // default to empty
        /// <summary>
        /// Use label if searching for node as localisation my influence content.
        /// </summary>
        public string label;

        // public DialogueDialNode AsDialogue
        // {
        //     get
        //     {
        //         if(GetType() != DialNodeType.DIALOGUE) throw new Exception("DialNode cannot be parsed as Dialogue {invalid type: "+GetType()+" }");

        //         return this as DialogueDialNode;
        //     }
        // }

        public DialCharacter Character
        {
            get
            {
                if(GetType() != DialNodeType.CHARACTER) throw new Exception("DialNode cannot be parsed as Character {invalid type: "+GetType()+" }");

                return (this as CharacterDialNode).character;
            }
        }

        public bool HasOptionPrompts
        {
            get
            {
                return GetType() == DialNodeType.DIALOGUE && (this as DialogueDialNode).promptOptions && (this as DialogueDialNode).optionPrompts.Length > 0;
            }
        }

        public string[] OptionPrompts
        {
            get
            {
                if(GetType() == DialNodeType.DIALOGUE)
                {
                    return (this as DialogueDialNode).optionPrompts;
                }
                return new string[0];
            }
        }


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

        /// <summary>
        /// ignore and pass through when Reading
        /// </summary>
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
        public override DialNodeType GetType() {return DialNodeType.EMPTY;}
    }
    [Serializable]
    public class StartDialNode : DialNode
    {
        public override DialNodeType GetType() {return DialNodeType.START;}
    }
    [Serializable]
    public class DialogueDialNode : DialNode
    {
        public override DialNodeType GetType() {return DialNodeType.DIALOGUE;}
        public string content;
        public bool promptOptions;
        public string[] optionPrompts;
    }
    [Serializable]
    public class BrancherDialNode : DialNode
    {
        public override DialNodeType GetType() {return DialNodeType.BRANCHER;}

    }
    [Serializable]
    public class BufferDialNode : DialNode
    {
        public readonly new bool buffer = true;
        public override DialNodeType GetType() {return DialNodeType.BUFFER;}
    }
    [Serializable]
    public class CharacterDialNode : DialNode
    {
        public override DialNodeType GetType() {return DialNodeType.CHARACTER;}
        public Operation operation = Operation.SPEAK;
        //character SO?
        [SerializeReference]
        public DialCharacter character;
        public bool setActive = false;
        public int slotID = 0;
        public int expressionID = 0;

        public enum Operation
        {
            SPEAK,
            SHOW,
            HIDE,
            MOVE,
            EXPRESS,
        }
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
