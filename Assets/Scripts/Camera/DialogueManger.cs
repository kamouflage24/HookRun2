using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueManger : MonoBehaviour
{
    public TMP_Text turtleTalk;
    public GameObject DialogSystem;
    [SerializeField] private TMP_Text interactionPrompt;
    [SerializeField, TextArea(3,10)] private string dialogueMessage = "ppssst... ppssst Over here!, Hello and welcome to the MAGICAL fishing grounds that lets animals speak and or change color., Dont worry! you're safe here and at the other depots!!, The names Tytus and you've got a lot of debt to pay I see., Look over to that box on the right and you can see what I mean!, not to worry though! the way to make it all up is to FISH!!, FISH like your life depends on it which it does., Once you have enough WEIGHT on the boat I recommend you sell'um., The way to do that is simple., put where you put your fish into the same box that shows debt and VABAM!!, Money in your Wallet., But do be careful we're not alone in this water., Out row the shark and you should be fine, by the way she loves face to face interactions., Good Luck out there!";

    private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();
    private bool dialogueStarted;
   
    void Start()
    {
        showMessage(dialogueMessage);
        UpdateInteraction();
    }
    private void Update()
    {
        if(playerColliders.Count == 0 || !Input.GetKeyDown(KeyCode.E))
        {
            return;
        }
        if(!DialogSystem.activeSelf)
        {
            showMessage(dialogueMessage);
            dialogueStarted = true;
            UpdateInteraction();
            return;
        }
        if (!dialogueStarted)
        {
            dialogueStarted = true;
            UpdateInteraction();
            return;
        }

        number++;
        if(number >= words.Length)
        {
            DialogSystem.SetActive(false);
            dialogueStarted = false;
            UpdateInteraction();
            return;
        }
        turtleTalk.text = words[number].Trim();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(IsPlayer(other) && playerColliders.Add(other))
        {
            UpdateInteraction();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (playerColliders.Remove(other))
        {
            UpdateInteraction();
        }
    }

    private static bool IsPlayer(Collider other)
    {
        Transform current = other.transform;
        while(current != null)
        {
            if(current.CompareTag("Player") || current.CompareTag("Boat")){
                
                return true;
            }
            current = current.parent;
        }
        return false;
    }

    private void UpdateInteraction()
    {
        if(interactionPrompt == null)
        {
            return;
        }
        interactionPrompt.text = dialogueStarted ? "*Pushes up top hat*" : "Psst.... psst Over here!! (press E to continue)";
        interactionPrompt.gameObject.SetActive(true);
    }

    string[] words;
    int number;

    // Update is called once per frame
    public void showMessage(string Message){

        number = 0;
        words = Message.Split(',');
        DialogSystem.SetActive(true);
        turtleTalk.text = words[number].Trim();
    }

}
