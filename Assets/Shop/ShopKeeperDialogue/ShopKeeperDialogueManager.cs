using FMOD.Studio;
using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;

/*
 * Make sure to set FMOD to only play one audio clip at a time so that audio clips dont overlap
 */

public class ShopKeeperDialogueManager : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private float typingSpeed;
    [SerializeField] private List<string> Dialogue;
    [SerializeField] private List<EventReference> voiceLines;
    private EventInstance voiceInstance;

    



    private string currentDialogue;
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private int dialogueIndex;
    private EventReference activeVoiceLine;
    private bool dialoguePlaying = false;

    //add SceneManager to the Master Scene


    public void StartDialogue()
    {
        if (dialoguePlaying)
        {
            Debug.Log("Still outputting voiceline");
            return;
        }

        if (Dialogue == null || Dialogue.Count == 0)
        {
            Debug.Log("THIS WASNT ON LIST");
            return;
        }

        dialogueIndex = Random.Range(0, Dialogue.Count);
        currentDialogue = Dialogue[dialogueIndex];
        activeVoiceLine = default;//set to empty values

        if (voiceLines != null && dialogueIndex < voiceLines.Count && !voiceLines[dialogueIndex].IsNull)
        {
            activeVoiceLine = voiceLines[dialogueIndex];
            AudioManager.PlayOneShot(activeVoiceLine);
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialoguePlaying = true;
        typingCoroutine = StartCoroutine(TypeText());
    }


    IEnumerator TypeText()
    {
        dialogueText.text = "";

        foreach (char letter in currentDialogue)
        {
           

            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);//wait for delay
        }


        typingCoroutine = null;
    }

    private void Update()
    {
        if (!dialoguePlaying)
            return;

        bool voiceStillPlaying = !activeVoiceLine.IsNull && AudioManager.IsPlaying(activeVoiceLine);
        if (voiceStillPlaying || typingCoroutine != null)
            return;

        dialoguePlaying = false;
    }

}
