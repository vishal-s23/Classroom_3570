using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ClassroomUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject questionPanel;
    public GameObject interactionPrompt;
    
    [Header("Question Panel Elements")]
    public InputField questionInput;
    public Text answerText;
    public Button askButton;
    public Button closeButton;
    public Text avatarNameText;
    
    [Header("Interaction Prompt Elements")]
    public Text promptText;
    
    private AIAvatar currentAvatar;
    private bool isPanelOpen = false;
    
    // Public method to check if panel is open
    public bool IsPanelOpen()
    {
        return isPanelOpen;
    }
    
    void Start()
    {
        CreateUI();
        HideQuestionPanel();
        
        if (askButton != null)
        {
            askButton.onClick.AddListener(OnAskButtonClicked);
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideQuestionPanel);
        }
    }
    
    void CreateUI()
    {
        // Create EventSystem if it doesn't exist (REQUIRED for UI interaction)
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();
        }
        
        // Create Canvas if it doesn't exist
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("UI Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // Create Question Panel
        if (questionPanel == null)
        {
            questionPanel = CreateQuestionPanel(canvas.transform);
        }
        
        // Create Interaction Prompt
        if (interactionPrompt == null)
        {
            interactionPrompt = CreateInteractionPrompt(canvas.transform);
        }
    }
    
    GameObject CreateQuestionPanel(Transform parent)
    {
        // Main panel
        GameObject panel = new GameObject("QuestionPanel");
        panel.transform.SetParent(parent, false);
        
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(700, 500);
        
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.15f, 0.15f, 0.25f, 0.98f);
        
        // Add shadow/outline effect
        Shadow shadow = panel.AddComponent<Shadow>();
        shadow.effectColor = new Color(0, 0, 0, 0.5f);
        shadow.effectDistance = new Vector2(5, -5);
        
        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panel.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.1f, 0.85f);
        titleRect.anchorMax = new Vector2(0.9f, 0.95f);
        titleRect.sizeDelta = Vector2.zero;
        
        avatarNameText = titleObj.AddComponent<Text>();
        avatarNameText.text = "Ask a Question";
        avatarNameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        avatarNameText.fontSize = 28;
        avatarNameText.alignment = TextAnchor.MiddleCenter;
        avatarNameText.color = new Color(1f, 0.9f, 0.4f);
        avatarNameText.fontStyle = FontStyle.Bold;
        
        // Add outline to title
        Outline titleOutline = titleObj.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0, 0, 0, 0.8f);
        titleOutline.effectDistance = new Vector2(2, -2);
        
        // Question Input
        GameObject inputObj = new GameObject("QuestionInput");
        inputObj.transform.SetParent(panel.transform, false);
        RectTransform inputRect = inputObj.AddComponent<RectTransform>();
        inputRect.anchorMin = new Vector2(0.1f, 0.65f);
        inputRect.anchorMax = new Vector2(0.9f, 0.8f);
        inputRect.sizeDelta = Vector2.zero;
        
        Image inputBg = inputObj.AddComponent<Image>();
        inputBg.color = new Color(0.95f, 0.95f, 1f);
        
        // Add outline to input field
        Outline inputOutline = inputObj.AddComponent<Outline>();
        inputOutline.effectColor = new Color(0.3f, 0.5f, 0.9f, 0.5f);
        inputOutline.effectDistance = new Vector2(2, -2);
        
        questionInput = inputObj.AddComponent<InputField>();
        
        GameObject inputTextObj = new GameObject("Text");
        inputTextObj.transform.SetParent(inputObj.transform, false);
        Text inputText = inputTextObj.AddComponent<Text>();
        inputText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        inputText.fontSize = 18;
        inputText.color = Color.black;
        inputText.supportRichText = false;
        
        RectTransform inputTextRect = inputTextObj.GetComponent<RectTransform>();
        inputTextRect.anchorMin = Vector2.zero;
        inputTextRect.anchorMax = Vector2.one;
        inputTextRect.sizeDelta = new Vector2(-10, -10);
        
        GameObject placeholderObj = new GameObject("Placeholder");
        placeholderObj.transform.SetParent(inputObj.transform, false);
        Text placeholderText = placeholderObj.AddComponent<Text>();
        placeholderText.text = "Type your question here...";
        placeholderText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        placeholderText.fontSize = 18;
        placeholderText.color = new Color(0.5f, 0.5f, 0.5f);
        placeholderText.fontStyle = FontStyle.Italic;
        
        RectTransform placeholderRect = placeholderObj.GetComponent<RectTransform>();
        placeholderRect.anchorMin = Vector2.zero;
        placeholderRect.anchorMax = Vector2.one;
        placeholderRect.sizeDelta = new Vector2(-10, -10);
        
        questionInput.textComponent = inputText;
        questionInput.placeholder = placeholderText;
        
        // Answer Text
        GameObject answerObj = new GameObject("AnswerText");
        answerObj.transform.SetParent(panel.transform, false);
        RectTransform answerRect = answerObj.AddComponent<RectTransform>();
        answerRect.anchorMin = new Vector2(0.1f, 0.3f);
        answerRect.anchorMax = new Vector2(0.9f, 0.6f);
        answerRect.sizeDelta = Vector2.zero;
        
        Image answerBg = answerObj.AddComponent<Image>();
        answerBg.color = new Color(0.25f, 0.25f, 0.35f, 1f);
        
        // Add border to answer box
        Outline answerOutline = answerObj.AddComponent<Outline>();
        answerOutline.effectColor = new Color(0.4f, 0.6f, 1f, 0.3f);
        answerOutline.effectDistance = new Vector2(2, -2);
        
        GameObject answerTextObj = new GameObject("Text");
        answerTextObj.transform.SetParent(answerObj.transform, false);
        answerText = answerTextObj.AddComponent<Text>();
        answerText.text = "The answer will appear here...";
        answerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        answerText.fontSize = 16;
        answerText.color = Color.white;
        answerText.alignment = TextAnchor.UpperLeft;
        
        RectTransform answerTextRect = answerTextObj.GetComponent<RectTransform>();
        answerTextRect.anchorMin = Vector2.zero;
        answerTextRect.anchorMax = Vector2.one;
        answerTextRect.sizeDelta = new Vector2(-20, -20);
        
        // Ask Button
        GameObject askButtonObj = new GameObject("AskButton");
        askButtonObj.transform.SetParent(panel.transform, false);
        RectTransform askButtonRect = askButtonObj.AddComponent<RectTransform>();
        askButtonRect.anchorMin = new Vector2(0.3f, 0.1f);
        askButtonRect.anchorMax = new Vector2(0.5f, 0.2f);
        askButtonRect.sizeDelta = Vector2.zero;
        
        Image askButtonImage = askButtonObj.AddComponent<Image>();
        askButtonImage.color = new Color(0.2f, 0.7f, 0.3f);
        
        askButton = askButtonObj.AddComponent<Button>();
        
        // Button color transitions
        ColorBlock askColors = askButton.colors;
        askColors.normalColor = new Color(0.2f, 0.7f, 0.3f);
        askColors.highlightedColor = new Color(0.3f, 0.85f, 0.4f);
        askColors.pressedColor = new Color(0.15f, 0.55f, 0.25f);
        askButton.colors = askColors;
        
        // Add shadow to button
        Shadow askShadow = askButtonObj.AddComponent<Shadow>();
        askShadow.effectColor = new Color(0, 0, 0, 0.5f);
        askShadow.effectDistance = new Vector2(3, -3);
        
        GameObject askButtonTextObj = new GameObject("Text");
        askButtonTextObj.transform.SetParent(askButtonObj.transform, false);
        Text askButtonText = askButtonTextObj.AddComponent<Text>();
        askButtonText.text = "Ask";
        askButtonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        askButtonText.fontSize = 20;
        askButtonText.color = Color.white;
        askButtonText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform askButtonTextRect = askButtonTextObj.GetComponent<RectTransform>();
        askButtonTextRect.anchorMin = Vector2.zero;
        askButtonTextRect.anchorMax = Vector2.one;
        askButtonTextRect.sizeDelta = Vector2.zero;
        
        // Close Button
        GameObject closeButtonObj = new GameObject("CloseButton");
        closeButtonObj.transform.SetParent(panel.transform, false);
        RectTransform closeButtonRect = closeButtonObj.AddComponent<RectTransform>();
        closeButtonRect.anchorMin = new Vector2(0.5f, 0.1f);
        closeButtonRect.anchorMax = new Vector2(0.7f, 0.2f);
        closeButtonRect.sizeDelta = Vector2.zero;
        
        Image closeButtonImage = closeButtonObj.AddComponent<Image>();
        closeButtonImage.color = new Color(0.7f, 0.2f, 0.2f);
        
        closeButton = closeButtonObj.AddComponent<Button>();
        
        // Button color transitions
        ColorBlock closeColors = closeButton.colors;
        closeColors.normalColor = new Color(0.7f, 0.2f, 0.2f);
        closeColors.highlightedColor = new Color(0.85f, 0.3f, 0.3f);
        closeColors.pressedColor = new Color(0.55f, 0.15f, 0.15f);
        closeButton.colors = closeColors;
        
        // Add shadow to button
        Shadow closeShadow = closeButtonObj.AddComponent<Shadow>();
        closeShadow.effectColor = new Color(0, 0, 0, 0.5f);
        closeShadow.effectDistance = new Vector2(3, -3);
        
        GameObject closeButtonTextObj = new GameObject("Text");
        closeButtonTextObj.transform.SetParent(closeButtonObj.transform, false);
        Text closeButtonText = closeButtonTextObj.AddComponent<Text>();
        closeButtonText.text = "Close";
        closeButtonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        closeButtonText.fontSize = 20;
        closeButtonText.color = Color.white;
        closeButtonText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform closeButtonTextRect = closeButtonTextObj.GetComponent<RectTransform>();
        closeButtonTextRect.anchorMin = Vector2.zero;
        closeButtonTextRect.anchorMax = Vector2.one;
        closeButtonTextRect.sizeDelta = Vector2.zero;
        
        return panel;
    }
    
    GameObject CreateInteractionPrompt(Transform parent)
    {
        GameObject prompt = new GameObject("InteractionPrompt");
        prompt.transform.SetParent(parent, false);
        
        RectTransform promptRect = prompt.AddComponent<RectTransform>();
        promptRect.anchorMin = new Vector2(0.5f, 0.1f);
        promptRect.anchorMax = new Vector2(0.5f, 0.1f);
        promptRect.pivot = new Vector2(0.5f, 0.5f);
        promptRect.sizeDelta = new Vector2(300, 60);
        
        Image promptBg = prompt.AddComponent<Image>();
        promptBg.color = new Color(0.1f, 0.1f, 0.2f, 0.85f);
        
        // Add glow effect to prompt
        Shadow promptShadow = prompt.AddComponent<Shadow>();
        promptShadow.effectColor = new Color(0.3f, 0.5f, 1f, 0.6f);
        promptShadow.effectDistance = new Vector2(0, 0);
        
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(prompt.transform, false);
        promptText = textObj.AddComponent<Text>();
        promptText.text = "Press E to interact";
        promptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        promptText.fontSize = 20;
        promptText.color = Color.white;
        promptText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        prompt.SetActive(false);
        return prompt;
    }
    
    void Update()
    {
        UpdateInteractionPrompt();
        
        // Only handle keyboard shortcuts if not typing in input field
        if (isPanelOpen)
        {
            // Allow Enter key to submit question (only if not in input field)
            if (Input.GetKeyDown(KeyCode.Return) && !IsInputFieldFocused())
            {
                OnAskButtonClicked();
            }
            
            // Allow Escape to close panel
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HideQuestionPanel();
            }
        }
    }
    
    bool IsInputFieldFocused()
    {
        if (questionInput != null)
        {
            return questionInput.isFocused;
        }
        return false;
    }
    
    void UpdateInteractionPrompt()
    {
        if (isPanelOpen)
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
            return;
        }
        
        // Check if player is near any avatar
        ClassroomManager manager = FindObjectOfType<ClassroomManager>();
        if (manager != null)
        {
            bool nearAvatar = false;
            foreach (AIAvatar avatar in manager.GetAllAvatars())
            {
                if (avatar.IsPlayerInRange())
                {
                    nearAvatar = true;
                    if (promptText != null)
                    {
                        promptText.text = "Press E to talk to " + avatar.avatarName;
                    }
                    break;
                }
            }
            
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(nearAvatar);
            }
        }
    }
    
    public void ShowQuestionPanel(AIAvatar avatar)
    {
        currentAvatar = avatar;
        isPanelOpen = true;
        
        // UNLOCK CURSOR so user can type and click buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        // DISABLE all game input while UI is open
        Time.timeScale = 1f; // Keep time running but we'll block input in controller
        
        if (questionPanel != null)
        {
            questionPanel.SetActive(true);
        }
        
        if (avatarNameText != null)
        {
            avatarNameText.text = "Ask " + avatar.avatarName;
        }
        
        if (answerText != null)
        {
            answerText.text = "Hello! I'm " + avatar.avatarName + ", your " + avatar.avatarRole + ". What would you like to know?";
        }
        
        if (questionInput != null)
        {
            questionInput.text = "";
            // Delay activation to ensure cursor is unlocked first
            StartCoroutine(ActivateInputFieldDelayed());
        }
    }
    
    IEnumerator ActivateInputFieldDelayed()
    {
        yield return new WaitForEndOfFrame();
        if (questionInput != null)
        {
            questionInput.Select();
            questionInput.ActivateInputField();
        }
    }
    
    public void HideQuestionPanel()
    {
        isPanelOpen = false;
        
        if (questionPanel != null)
        {
            questionPanel.SetActive(false);
        }
        
        currentAvatar = null;
        
        // LOCK CURSOR BACK for first-person controls
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void OnAskButtonClicked()
    {
        if (currentAvatar == null || questionInput == null || answerText == null)
        {
            return;
        }
        
        string question = questionInput.text.Trim();
        
        if (string.IsNullOrEmpty(question))
        {
            answerText.text = "Please type a question first!";
            return;
        }
        
        // Show loading message
        answerText.text = "Thinking...";
        
        // Get answer from avatar (now async with Gemini API)
        currentAvatar.AnswerQuestion(question, (answer) =>
        {
            if (answerText != null)
            {
                answerText.text = answer;
            }
        });
        
        questionInput.text = "";
        questionInput.ActivateInputField();
    }
}
