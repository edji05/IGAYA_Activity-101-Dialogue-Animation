using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueAnimator : MonoBehaviour
{
    [Header("UI Assignment (TextMeshPro)")]
    // Link your main TextMeshPro UI object here
    public TMP_Text dialogueText;

    [Header("Conversation Data")]
    // Input all your dialogue lines here
    [TextArea(1, 3)]
    public string[] conversation;

    [Header("Animation Settings")]
    public float typingSpeed = 0.05f;

    // Internal State Variables
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        if (conversation.Length > 0)
        {
            StartDialogue();
        }
        else
        {
            Debug.LogError("No dialogue lines defined in the conversation array!");
        }
    }

    void Update()
    {
        // --- INPUT DETECTION USING LEGACY SYSTEM ---
        // Checks for Spacebar or Left Mouse Button down
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            HandleNextLine();
        }
    }

    private void HandleNextLine()
    {
        if (isTyping)
        {
            // SKIP: Stop the typing animation and display the full text
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            dialogueText.text = conversation[currentLineIndex];
            isTyping = false;
        }
        else
        {
            // ADVANCE: Move to the next line
            currentLineIndex++;
            if (currentLineIndex < conversation.Length)
            {
                StartDialogue();
            }
            else
            {
                // End of Conversation
                dialogueText.text = "--- Conversation Ended ---";
            }
        }
    }

    public void StartDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        string currentLine = conversation[currentLineIndex];

        typingCoroutine = StartCoroutine(AnimateText(currentLine));
    }

    IEnumerator AnimateText(string textToAnimate)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in textToAnimate.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
}