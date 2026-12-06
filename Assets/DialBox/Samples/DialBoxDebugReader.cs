using System.Collections;
using UnityEngine;
using Westhouse.DialBox;

public class DialBoxDebugReader : MonoBehaviour
{
    
    [SerializeField] private bool playOnStart;
    [SerializeField] private DialBox dialBox;
    void Start()
    {
        if(playOnStart) Play();
    }

    public void Play()
    {
        StartCoroutine(PlayRoutine());
    }

    int optionRoute = 0;
    private IEnumerator PlayRoutine()
    {

        DialBoxStreamer dbStream = new DialBoxStreamer(dialBox);

        optionRoute = 0;  // reset after use

        while(!dbStream.EndOfBranch(optionRoute)) // will exit if EOF
        {
            yield return new WaitForSeconds(0.1f);
            string nextDialogue = dbStream.NextDialogue(optionRoute);


            Debug.Log(nextDialogue + "\n");

            foreach(var effect in dbStream.dialogueEffectsTriggered)
            {
                Debug.Log("Effect triggered: "+ effect.GetType());
                //assume it is a character effeect
                Debug.Log("Character Name: " + (effect as DialBoxStreamer.CharacterEffect).Character.name);
            }

            if(dbStream.HasPromptOptions)
            {
                string[] options = dbStream.GetPromptOptions();

                for(int i = 0; i < options.Length; i++)
                {
                    Debug.Log("\nPress " + i + " : " + options[i]);
                }

                int inputIndex = -1;
                while(inputIndex < 0) 
                {
                    yield return null;

                    if(Input.GetKeyDown(KeyCode.Alpha0)) inputIndex = 0;
                    if(Input.GetKeyDown(KeyCode.Alpha1)) inputIndex = 1;
                    if(Input.GetKeyDown(KeyCode.Alpha2)) inputIndex = 2;
                    if(Input.GetKeyDown(KeyCode.Alpha3)) inputIndex = 3;
                    if(Input.GetKeyDown(KeyCode.Alpha4)) inputIndex = 4;
                    if(Input.GetKeyDown(KeyCode.Alpha5)) inputIndex = 5;
                    if(Input.GetKeyDown(KeyCode.Alpha6)) inputIndex = 6;
                    if(Input.GetKeyDown(KeyCode.Alpha7)) inputIndex = 7;
                    if(Input.GetKeyDown(KeyCode.Alpha8)) inputIndex = 8;
                    if(Input.GetKeyDown(KeyCode.Alpha9)) inputIndex = 9;
                }

                optionRoute = inputIndex;
                continue; // skip enter to continue

            }

            Debug.Log("\nPress Enter to Continue");

            while (!Input.GetKeyDown(KeyCode.Return)) // wait until enter pressed
            {
                yield return null;
            }
        }

        Debug.Log(name + ": Dialogue has finished");
    }

}
