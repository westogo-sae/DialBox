using System;
using System.Collections.Generic;
using UnityEngine;

namespace Westhouse.DialBox
{

    public class DialBoxStreamer
    {  
        private DialBox loadedDial;
        private DialNode currentNode;
        private List<DialNode> routeHistory;

        public bool HasPromptOptions {
        get{
            return currentNode.HasOptionPrompts;
        }}

        public DialCharacter activeSpeaker {get; private set;}
        /// <summary>
        /// All Dialogue Effects that Triggered since Last Next call;
        /// </summary>
        public List<DialEffect> DialogueEffectsTriggered {get; private set;}
        public DialBoxStreamer(DialBox dialBox)
        {
            if(dialBox == null) throw new Exception("Cannot Initilise DialBoxStreamer with null dialbox, check references");

            loadedDial = dialBox;
            currentNode = loadedDial.vNodes[0].dialNode; // node[0] is assumed as Start
            routeHistory = new();
        }


        /// <summary>
        /// Checks if there are any dilogue nodes along a route
        /// </summary>
        /// <param name="route"></param>
        /// <returns></returns>
        public bool EndOfBranch(int route = 0)
        {
            bool EOB = NextDialogue(route) == null;
            List<DialEffect> tempEffects = DialogueEffectsTriggered;
            Previous();
            DialogueEffectsTriggered = tempEffects; // reset any updated effects from traversal
            return(EOB);        
        }

        public bool EndOfBranchRaw()
        {
            //no out nodes
            return currentNode.NodeOutRefsRaw.Count <= 0;
        }

        /// <summary>
        /// gets the Text of the Next Dialogue Node in Dialogue Tree, Warning will pass through nodes of other types!! 
        /// Will populate DialogueEffectTriggered with effect nodes passed through;
        /// </summary>
        /// <param name="route">The node option to traverse to is there are multiple</param>
        /// <returns>null if end of branch</returns>
        public string NextDialogue(int route = 0)
        {
            DialogueEffectsTriggered = new();
            do 
            { 
                if(NextRaw(route) == null) return null;  //reached the end
            }
            while(currentNode.GetType() != DialNodeType.DIALOGUE); //check next if not dialogue

            string content = (currentNode as DialogueDialNode).content;
            if(loadedDial.localiser != null) content = loadedDial.localiser.Localise(content, Localiser.LocaliseType.DIALOGUECONTENT);

            return content;
        }

        /// <summary>
        /// Load the Next Dialogue Node in Dialogue Tree using prompt option
        /// </summary>
        /// <param name="routePromptOption">the prompted option for the next node</param>
        /// <returns>null if requested prompt option does not exist</returns>
        public string NextDialogue(string routePromptOption)
        {
            int optionIndex = -1;
            string[] options = currentNode.OptionPrompts;
            for(int i = 0; i < options.Length; i++)
            {
                if(options[i] == routePromptOption)
                {
                    optionIndex = i;
                    break;
                }
            }
            if(optionIndex < 0) // was not found
            {
                Debug.LogWarning($"Dialogue prompt option: \"{routePromptOption}\" was not found, This may end execution early");
                return null;
            }
            //otherwise use index
            return NextDialogue(optionIndex);
        }



        /// <summary>
        /// Same functionality as Next, but includes buffers
        /// </summary>
        public DialNode NextRaw(int route = 0)
        {
            List<DialNode> nextNodes = currentNode.NodeOutRefsRaw;

            if(nextNodes.Count <= 0) return null;

            route = Math.Clamp(route, 0, nextNodes.Count - 1);

            routeHistory.Add(currentNode); // remember last node
            currentNode = nextNodes[route];

            if(currentNode.GetType() == DialNodeType.CHARACTER)
                AddCharacterEffectFromNode(currentNode as CharacterDialNode);

            return currentNode;
        }

        private void AddCharacterEffectFromNode(CharacterDialNode node)
        {
            if(node.operation != CharacterDialNode.Operation.SPEAK) //prevent double adding speak effects
                DialogueEffectsTriggered.Add(new CharacterEffect(node, loadedDial.localiser));
            if(node.setActive) // speak event occured add additionally
            {
                CharacterSpeakEffect speakEff = new CharacterSpeakEffect(node, loadedDial.localiser);
                DialogueEffectsTriggered.Add(speakEff); //add a speak specific Effect
                activeSpeaker = speakEff.Character;
            }
        }

        /// <summary>
        /// Moves the Streamer back up the tree along the route traversed
        /// </summary>
        /// <returns>null if start of tree</returns>
        public string Previous()
        {
            do 
            {
                
                if(PreviousRaw()==null || currentNode.GetType() == DialNodeType.START) return null; //exit if at startNode
            }  
            while(currentNode.GetType() != DialNodeType.DIALOGUE); // allow reversing to start

            
            string content = (currentNode as DialogueDialNode).content;
            if(loadedDial.localiser != null) content = loadedDial.localiser.Localise(content, Localiser.LocaliseType.DIALOGUECONTENT);

            return content;
        }

        /// <summary>
        /// Same functionality as Reverse, but includes buffers
        /// </summary>
        public DialNode PreviousRaw()
        {
            int lastNodeIndex = routeHistory.Count - 1;
            if(lastNodeIndex < 0) return null; // exit if at start

            currentNode = routeHistory[lastNodeIndex];
            routeHistory.RemoveAt(lastNodeIndex);
            return currentNode;
        }

        public string[] GetPromptOptions()
        {
            if(!HasPromptOptions) return new string[0];

            string[] prompts = currentNode.OptionPrompts;
            if(loadedDial.localiser == null) return prompts;

            string [] localePrompts = new string[prompts.Length];

            for(int i = 0; i < prompts.Length; i++)
            {
                localePrompts[i] = loadedDial.localiser.Localise(prompts[i], Localiser.LocaliseType.DIALOGUEOPTION);
            }
            return localePrompts;
        }


        #region dialogue Effects
        public abstract class DialEffect
        {
            public new abstract DailEffectType GetType();
        }

        
        public class CharacterEffect : DialEffect
        {
            private CharacterDialNode nodeRef;
            private DialCharacter localisedCharacter;
            /// <summary>
            /// A localised copy of the Character triggering the Character Effect
            /// </summary>
            public DialCharacter Character {get{return localisedCharacter;}}
            /// <summary>
            /// the slot ID For the Character Effect
            /// Set by CHARACTER_SHOW & CHARACTER_MOVE
            /// </summary>
            public int slotID;

            /// <summary>
            /// the expression ID For the Character Effect
            /// Set by CHARACTER_SHOW & CHARACTER_EXPRESS
            /// </summary>
            public int expressionID;
            public CharacterEffect(CharacterDialNode characterDialNode, Localiser localiser = null)
            {
                nodeRef = characterDialNode;

                //localise character
                localisedCharacter = ScriptableObject.Instantiate<DialCharacter>(nodeRef.character);
                if(localiser != null)
                    localisedCharacter.name = localiser.Localise(localisedCharacter.name, Localiser.LocaliseType.CHARACTERNAME);
            }
            public override DailEffectType GetType()
            {
                switch(nodeRef.operation)
                {
                    case CharacterDialNode.Operation.HIDE: return DailEffectType.CHARACTER_HIDE;
                    case CharacterDialNode.Operation.MOVE: return DailEffectType.CHARACTER_MOVE;
                    case CharacterDialNode.Operation.SHOW: return DailEffectType.CHARACTER_SHOW;
                    default: return DailEffectType.CHARACTER_SPEAK;
                }
                
            }
        }
        public class CharacterSpeakEffect : CharacterEffect // imagine using a boolean (hehe :3)
        {
            public CharacterSpeakEffect(CharacterDialNode characterDialNode, Localiser localiser = null) : base(characterDialNode, localiser)
            {
            }
            public override DailEffectType GetType()
            {
                return DailEffectType.CHARACTER_SPEAK;
            }
        }


        public enum DailEffectType
        {
            CHARACTER_SHOW,
            CHARACTER_HIDE,
            CHARACTER_MOVE,
            CHARACTER_SPEAK,
        }

        #endregion
    }
}
