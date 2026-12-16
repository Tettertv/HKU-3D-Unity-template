using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Typing")]
    [SerializeField] private float charactersPerSecond = 10f;

    private DialogueData currentDialogue;
    private int currentLineIndex;

    private Coroutine typingCoroutine;
    private bool isTyping;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
        }
    }

    private void ShowLine()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = currentDialogue.lines[currentLineIndex].GetLocalizedString();
        dialogueText.maxVisibleCharacters = 0;

        typingCoroutine = StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;

        dialogueText.ForceMeshUpdate();
        int totalChars = dialogueText.textInfo.characterCount;

        int visibleChars = 0;

        float timer = 0f;

        while (visibleChars < totalChars)
        {
            timer += Time.deltaTime * charactersPerSecond;
            int newCount = Mathf.FloorToInt(timer);

            if (newCount > visibleChars)
            {
                visibleChars = newCount;
                dialogueText.maxVisibleCharacters = visibleChars;
            }

            yield return null;
        }

        isTyping = false;
    }

    public void StartDialogue(DialogueData data)
    {
        currentDialogue = data;
        currentLineIndex = 0;

        dialogueBox.SetActive(true); //Or play some kind of animation
        ShowLine();
        InputManager.Instance.StartDialogueInput();
    }

    public void EndDialogue()
    {
        dialogueBox.SetActive(false); //Or animation or sum
        currentDialogue = null;

        InputManager.Instance.StopDialogueInput();
        // Hide the ui and shi
    }

    public void SkipText()
    {
        if (isTyping)
        {
            CompleteLine();
            return;
        }

        currentLineIndex++;

        if (currentLineIndex >= currentDialogue.lines.Length)
        {
            EndDialogue();
        }
        else
        {
            ShowLine();
        }
    }

    private void CompleteLine()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.maxVisibleCharacters = int.MaxValue;
        isTyping = false;
    }
}

