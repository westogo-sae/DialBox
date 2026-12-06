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

        /// <summary>
        ///  If the current node has any Prompted options set
        /// </summary>
        public bool HasPromptOptions {
        get{
            return currentNode.HasOptionPrompts;
        }}

        /// <summary>
        /// The Currently active speaker if any (null if none)
        /// </summary>
        public DialCharacter activeSpeaker {get; private set;}
        /// <summary>
        /// all dialogue effects triggered since last Dialogue Node, Use this to update characters
        /// </summary>
        public List<DialEffect> dialogueEffectsTriggered {get; private set;}
        public DialBoxStreamer(DialBox dialBox)
        {
            if(dialBox == null) throw new Exception("Cannot Initilise DialBoxStreamer with null dialbox, check references");

            loadedDial = dialBox;
            currentNode = loadedDial.vNodes[0].dialNode; // node[0] is assumed as Start
            routeHistory = new();
        }


        /// <summary>
        /// Checks if There are any more dialogue Nodes in Branch
        /// </summary>
        /// <param name="route">The route to check if there are multiple</param>
        /// <returns>true if no More Dialogue Nodes</returns>
        public bool EndOfBranch(int route = 0)
        {
            bool EOB = NextDialogue(route) == null;
            List<DialEffect> tempEffects = dialogueEffectsTriggered;
            Previous();
            dialogueEffectsTriggered = tempEffects; // reset any updated effects from traversal
            return(EOB);        
        }

        /// <summary>
        /// Checks if the current node has any child nodes at all. Warning: Use at own risk
        /// </summary>
        /// <returns></returns>
        public bool EndOfBranchRaw()
        {
            //no out nodes
            return currentNode.NodeOutRefsRaw.Count <= 0;
        }

        /// <summary>
        /// Gets the Text of the Next Dialogue Node in the Dialogue Tree and moves the streamer forward. 
        /// Will pass through nodes of other types!! 
        /// </summary>
        /// <param name="route">The route to traverse if there are multiple outputs / choices</param>
        /// <returns>The next dialogue in the branch.
        /// Will return null if end of branch</returns>
        public string NextDialogue(int route = 0)
        {
            dialogueEffectsTriggered = new();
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
        /// Gets the Text of the Next Dialogue Node in the Dialogue Tree and moves the streamer forward. 
        /// Will pass through nodes of other types!! 
        /// </summary>
        /// <param name="routePromptOption">The the prompt option of the route to traverse if there are multiple outputs / choices</param>
        /// <returns>the next dialogue in the branch.
        /// Will return null if end of Branch or no given prompt option does not exist
        /// </returns>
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
        /// Gets the Next Raw Node in, and moves streamer forward excactly one node. Warning: use at own risk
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
                dialogueEffectsTriggered.Add(new CharacterEffect(node, loadedDial.localiser));
            if(node.setActive) // speak event occured add additionally
            {
                CharacterSpeakEffect speakEff = new CharacterSpeakEffect(node, loadedDial.localiser);
                dialogueEffectsTriggered.Add(speakEff); //add a speak specific Effect
                activeSpeaker = speakEff.Character;
            }
        }

        /// <summary>
        /// Gets the Text of the Previous Dialogue Node Traversed and moves the streamer backward. 
        /// Will pass through nodes of other types!! 
        /// </summary>
        /// <returns> the previous dialogue traversed
	    ///Will return null if at start of tree
        ///</returns>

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
        /// Gets the Raw Node in previous traversal path, and moves streamer backwards excactly one node. Warning: use at own risk
        /// </summary>
        public DialNode PreviousRaw()
        {
            int lastNodeIndex = routeHistory.Count - 1;
            if(lastNodeIndex < 0) return null; // exit if at start

            currentNode = routeHistory[lastNodeIndex];
            routeHistory.RemoveAt(lastNodeIndex);
            return currentNode;
        }

        /// <summary>
        /// Gets the Prompted options of the current node if there is any
        /// </summary>
        /// <returns>the prompt options.
        /// returns empty array if none
        /// </returns>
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

            /// <returns>returns the type of Dialeffect this is</returns>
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
                    case CharacterDialNode.Operation.EXPRESS: return DailEffectType.CHARACTER_EXPRESS;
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
            CHARACTER_EXPRESS,

        }

        #endregion
    }
}
