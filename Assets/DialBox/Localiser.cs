using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Westhouse.DialBox
{

    [CreateAssetMenu(fileName = "Localiser", menuName = "Scriptable Objects/Localiser")]
    public class Localiser : ScriptableObject
    {
        [System.Serializable]
        private class SerializableBankItem // used to save hasehes
        {
            public string key;
            public string value; 
            public SerializableBankItem(string key, string value)
            {
                this.key = key;
                this.value = value;
            }
        }

        [SerializeReference]
        private SerializableBankItem[] serilizedContentHash;
        public Dictionary<string, string> dialogueContentBank;
        [SerializeReference]
        private SerializableBankItem[] serilizedOptionHash;
        public Dictionary<string, string> dialogueOptionsBank;
        [SerializeReference]
        private SerializableBankItem[] serilizedcharacterHash;
        public Dictionary<string, string> characterNameBank;

        void OnEnable()
        {
            TryLoadHashes();
        }

        public void SaveHashes() // I know... I'm Sorry
        {

            if(dialogueContentBank != null)
            {
                string[] keys = dialogueContentBank.Keys.ToArray();
                serilizedContentHash = new SerializableBankItem[keys.Length];
                for(int i = 0; i < keys.Length; i++)
                {
                    serilizedContentHash[i] = new SerializableBankItem(keys[i], dialogueContentBank[keys[i]]);
                }
            }

            if(dialogueOptionsBank != null)
            {
                string[] keys = dialogueOptionsBank.Keys.ToArray();
                serilizedOptionHash = new SerializableBankItem[keys.Length];
                for(int i = 0; i < keys.Length; i++)
                {
                    serilizedOptionHash[i] = new SerializableBankItem(keys[i], dialogueOptionsBank[keys[i]]);
                }
            }

            if(characterNameBank != null)
            {
                string[] keys = characterNameBank.Keys.ToArray();
                serilizedcharacterHash = new SerializableBankItem[keys.Length];
                for(int i = 0; i < keys.Length; i++)
                {
                    serilizedcharacterHash[i] = new SerializableBankItem(keys[i], characterNameBank[keys[i]]);
                }
            }
        }

        public void TryLoadHashes()
        {
            if(serilizedContentHash != null)
            {
                dialogueContentBank = new();
                foreach(var item in serilizedContentHash)
                {
                    dialogueContentBank.Add(item.key, item.value);
                }
            }
            if(serilizedOptionHash != null)
            {
                dialogueOptionsBank = new();
                foreach(var item in serilizedOptionHash)
                {
                    dialogueOptionsBank.Add(item.key, item.value);
                }
            }
            if(serilizedcharacterHash != null)
            {
                characterNameBank = new();
                foreach(var item in serilizedcharacterHash)
                {
                    characterNameBank.Add(item.key, item.value);
                }
            }
        }

        /// <summary>
        /// populates Locale banks with new keys
        /// Does not remove existing keys / values
        /// </summary>
        public void Populate(string[] dialogueContent, string[] dialogueOptions, string[] characterNames)
        {
            PopulateBank(ref dialogueContentBank, dialogueContent);
            PopulateBank(ref dialogueOptionsBank, dialogueOptions);
            PopulateBank(ref characterNameBank, characterNames);
            SaveHashes();
        }

        private void PopulateBank(ref Dictionary<string, string> bank, string[] populateKeys)
        {
            if(bank == null) bank = new();

            foreach(string newKey in populateKeys)
            {
                if(bank.ContainsKey(newKey)) continue;
                if(newKey == "") continue; // skip if empty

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
            SaveHashes();
        }

        /// <summary>
        /// Removes keys / values not in inputs
        /// </summary>
        public void Clean(string[] dialogueContent, string[] dialogueOptions, string[] characterNames)
        {
            CleanBank(dialogueContentBank, dialogueContent);
            CleanBank(dialogueOptionsBank, dialogueOptions);
            CleanBank(characterNameBank, characterNames);
            SaveHashes();
        }

        private void CleanBank(Dictionary<string, string> bank, string[] retains)
        {
            if(bank == null) return;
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
                    if(dialogueContentBank != null && dialogueContentBank.ContainsKey(text))
                        locale = dialogueContentBank[text];
                    else
                        locale = text;
                break;
                case LocaliseType.DIALOGUEOPTION: 
                    if(dialogueOptionsBank != null && dialogueOptionsBank.ContainsKey(text))
                        locale = dialogueOptionsBank[text];
                    else
                        locale = text;
                break;
                case LocaliseType.CHARACTERNAME: 
                    if(characterNameBank != null && characterNameBank.ContainsKey(text))
                        locale = characterNameBank[text];
                    else
                        locale = text;
                break;
                default: locale = text; break;// invalid option
            }
            if(locale == "") locale = text; // if empty default to original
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
