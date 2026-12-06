using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Westhouse.DialBox
{

    [CreateAssetMenu(fileName = "Localiser", menuName = "Scriptable Objects/Localiser")]
    public class Localiser : ScriptableObject
    {
        public Dictionary<string, string> dialogueContentBank;
        public Dictionary<string, string> dialogueOptionsBank;
        public Dictionary<string, string> characterNameBank;

        /// <summary>
        /// populates Locale banks with new keys
        /// Does not remove existing keys / values
        /// </summary>
        public void Populate(string[] dialogueContent, string[] dialogueOptions, string[] characterNames)
        {
            PopulateBank(dialogueContentBank, dialogueContent);
            PopulateBank(dialogueOptionsBank, dialogueOptions);
            PopulateBank(characterNameBank, characterNames);
        }

        private void PopulateBank(Dictionary<string, string> bank, string[] populateKeys)
        {
            if(bank == null) bank = new();

            foreach(string newKey in populateKeys)
            {
                if(bank.ContainsKey(newKey)) continue;

                bank.Add(newKey, "");
            }
        }

        /// <summary>
        /// Deletes all Locale Banks in Loclaiser
        /// </summary>
        public void Purge()
        {
            dialogueContentBank = new();
            dialogueOptionsBank = new();
            characterNameBank = new();
        }

        /// <summary>
        /// Removes keys / values not in inputs
        /// </summary>
        public void Clean(string[] dialogueContent, string[] dialogueOptions, string[] characterNames)
        {
            CleanBank(dialogueContentBank, dialogueContent);
            CleanBank(dialogueOptionsBank, dialogueOptions);
            CleanBank(characterNameBank, characterNames);
        }

        private void CleanBank(Dictionary<string, string> bank, string[] retains)
        {
            string[] keys = bank.Keys.ToArray();
            for(int i = keys.Length -1 ; i >= 0; i--) // reverse order to avoid shortening (idk what it's called) issues
            {
                if(!retains.Contains(keys[i])) // should not retain
                    bank.Remove(keys[i]);
            }
        }

        /// <summary>
        /// Localises a given input text using the corrosponding bank
        /// </summary>
        /// <param name="type">the type of locale bank to pull from</param>
        /// <returns>the localised sting, will return original string if locale not found or empty</returns>
        public string Localise(string text, LocaliseType type)
        {
            string locale;
            switch(type)
            {
                case LocaliseType.DIALOGUECONTENT: 
                    if(dialogueContentBank.ContainsKey(text))
                        locale = dialogueContentBank[text];
                    else
                        locale = text;
                break;
                case LocaliseType.DIALOGUEOPTION: 
                    if(dialogueOptionsBank.ContainsKey(text))
                        locale = dialogueOptionsBank[text];
                    else
                        locale = text;
                break;
                case LocaliseType.CHARACTERNAME: 
                    if(characterNameBank.ContainsKey(text))
                        locale = characterNameBank[text];
                    else
                        locale = text;
                break;
                default: locale = text; break;// invalid option
            }

            return locale;

        }

        public enum LocaliseType
        {
            DIALOGUECONTENT,
            DIALOGUEOPTION,
            CHARACTERNAME,
        }
    }
}
