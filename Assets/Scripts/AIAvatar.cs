using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AIAvatar : MonoBehaviour
{
    [Header("Avatar Settings")]
    public string avatarName = "AI Teacher";
    public string avatarRole = "Mathematics Teacher";
    
    [Header("Visual Settings")]
    public Color avatarColor = Color.blue;
    public GameObject nameTagCanvas;
    public Text nameTagText;
    public GameObject speechBubble;
    public Text speechBubbleText;
    
    [Header("Animation Settings")]
    public float idleAnimationSpeed = 1f;
    public float talkAnimationSpeed = 1.5f;
    public bool isAnimating = false;
    
    [Header("Interaction Settings")]
    public float interactionRange = 5f;
    public KeyCode interactionKey = KeyCode.E;
    
    private Transform playerTransform;
    private bool playerInRange = false;
    private Renderer avatarRenderer;
    private Vector3 originalScale;
    private float idleTimer = 0f;
    
    // Knowledge base for Q&A (fallback)
    private Dictionary<string, string> knowledgeBase = new Dictionary<string, string>();
    
    // Gemini API integration
    private GeminiAPI geminiAPI;
    public bool useGeminiAPI = true;
    
    void Start()
    {
        InitializeKnowledgeBase();
        SetupAvatar();
        FindPlayer();
        
        // Setup Gemini API
        geminiAPI = gameObject.AddComponent<GeminiAPI>();
        
        // Setup name tag
        if (nameTagText != null)
        {
            nameTagText.text = avatarName + "\n" + avatarRole;
        }
        
        // Hide speech bubble initially
        if (speechBubble != null)
        {
            speechBubble.SetActive(false);
        }
        
        originalScale = transform.localScale;
    }
    
    void InitializeKnowledgeBase()
    {
        // Mathematics questions
        knowledgeBase.Add("algebra", "Algebra is a branch of mathematics dealing with symbols and the rules for manipulating those symbols. It's a unifying thread of almost all mathematics.");
        knowledgeBase.Add("calculus", "Calculus is the mathematical study of continuous change. It has two major branches: differential calculus and integral calculus.");
        knowledgeBase.Add("geometry", "Geometry is a branch of mathematics concerned with properties of space such as distance, shape, size, and relative position of figures.");
        knowledgeBase.Add("math", "Mathematics is the study of numbers, quantities, shapes, and patterns. It's fundamental to understanding the world around us!");
        knowledgeBase.Add("equation", "An equation is a mathematical statement that shows two expressions are equal, typically using the '=' symbol.");
        
        // Science questions
        knowledgeBase.Add("physics", "Physics is the natural science that studies matter, its motion and behavior through space and time, and the related entities of energy and force.");
        knowledgeBase.Add("chemistry", "Chemistry is the scientific study of the properties and behavior of matter. It is a natural science that covers the elements that make up matter.");
        knowledgeBase.Add("biology", "Biology is the natural science that studies life and living organisms, including their physical structure, chemical processes, molecular interactions, and evolution.");
        knowledgeBase.Add("science", "Science is a systematic way of learning about the natural world through observation and experimentation!");
        knowledgeBase.Add("atom", "An atom is the smallest unit of matter that retains the properties of an element. It consists of protons, neutrons, and electrons.");
        
        // General questions
        knowledgeBase.Add("hello", "Hello! I'm " + avatarName + ", your " + avatarRole + ". How can I help you learn today?");
        knowledgeBase.Add("hi", "Hi there! Welcome to our virtual classroom. Feel free to ask me any questions!");
        knowledgeBase.Add("hey", "Hey! Great to see you! What would you like to learn about today?");
        knowledgeBase.Add("help", "I can answer questions about various subjects. Try asking me about mathematics, science, or any educational topic!");
        knowledgeBase.Add("who are you", "I'm " + avatarName + ", an AI-powered teaching assistant here to help you learn!");
        knowledgeBase.Add("thanks", "You're very welcome! Keep asking questions - that's how we learn!");
        knowledgeBase.Add("thank you", "My pleasure! I'm here to help you succeed!");
        
        // Classroom specific
        knowledgeBase.Add("teach", "I can teach various subjects including Mathematics, Science, History, and more. What would you like to learn about?");
        knowledgeBase.Add("learn", "Learning is a journey! Ask questions, practice regularly, and don't be afraid to make mistakes. I'm here to guide you!");
        knowledgeBase.Add("question", "Great! I love questions! Ask me anything about the subjects I teach!");
    }
    
    void SetupAvatar()
    {
        avatarRenderer = GetComponentInChildren<Renderer>();
        if (avatarRenderer != null)
        {
            avatarRenderer.material.color = avatarColor;
        }
    }
    
    void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("MainCamera");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
    
    void Update()
    {
        if (playerTransform == null)
        {
            FindPlayer();
            return;
        }
        
        // Check distance to player
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        playerInRange = distance <= interactionRange;
        
        // Idle animation
        if (!isAnimating)
        {
            IdleAnimation();
        }
        
        // Face the player when in range
        if (playerInRange)
        {
            FacePlayer();
            
            // Show interaction prompt
            if (Input.GetKeyDown(interactionKey))
            {
                ClassroomUIManager uiManager = FindObjectOfType<ClassroomUIManager>();
                if (uiManager != null)
                {
                    uiManager.ShowQuestionPanel(this);
                }
            }
        }
        
        // Always make name tag face camera
        if (nameTagCanvas != null && playerTransform != null)
        {
            nameTagCanvas.transform.LookAt(playerTransform);
            nameTagCanvas.transform.Rotate(0, 180, 0);
        }
    }
    
    void IdleAnimation()
    {
        idleTimer += Time.deltaTime * idleAnimationSpeed;
        float bobAmount = Mathf.Sin(idleTimer) * 0.1f;
        transform.localScale = originalScale + new Vector3(0, bobAmount, 0);
    }
    
    void FacePlayer()
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }
    
    public void AnswerQuestion(string question, System.Action<string> callback)
    {
        if (useGeminiAPI && geminiAPI != null)
        {
            // Use Gemini API for intelligent responses
            StartCoroutine(GetGeminiResponse(question, callback));
        }
        else
        {
            // Use local knowledge base as fallback
            string answer = GetLocalAnswer(question);
            callback?.Invoke(answer);
        }
    }
    
    IEnumerator GetGeminiResponse(string question, System.Action<string> callback)
    {
        bool responseReceived = false;
        string finalAnswer = "";
        
        geminiAPI.AskQuestion(question, avatarRole, (response) =>
        {
            finalAnswer = response;
            responseReceived = true;
            StartCoroutine(ShowSpeechBubble(response));
        });
        
        // Wait for response with timeout
        float timeout = 10f;
        float elapsed = 0f;
        
        while (!responseReceived && elapsed < timeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        if (!responseReceived)
        {
            // Timeout - use fallback
            finalAnswer = GetLocalAnswer(question);
            StartCoroutine(ShowSpeechBubble(finalAnswer));
        }
        
        callback?.Invoke(finalAnswer);
    }
    
    string GetLocalAnswer(string question)
    {
        string normalizedQuestion = question.ToLower().Trim();
        
        // Check for exact matches
        if (knowledgeBase.ContainsKey(normalizedQuestion))
        {
            StartCoroutine(ShowSpeechBubble(knowledgeBase[normalizedQuestion]));
            return knowledgeBase[normalizedQuestion];
        }
        
        // Check for partial matches
        foreach (KeyValuePair<string, string> entry in knowledgeBase)
        {
            if (normalizedQuestion.Contains(entry.Key) || entry.Key.Contains(normalizedQuestion))
            {
                StartCoroutine(ShowSpeechBubble(entry.Value));
                return entry.Value;
            }
        }
        
        // Default response
        string defaultResponse = "That's an interesting question! I don't have that information right now, but I'm always learning. Try asking about mathematics, science, or general learning topics!";
        StartCoroutine(ShowSpeechBubble(defaultResponse));
        return defaultResponse;
    }
    
    IEnumerator ShowSpeechBubble(string message)
    {
        if (speechBubble != null && speechBubbleText != null)
        {
            speechBubbleText.text = message;
            speechBubble.SetActive(true);
            
            // Animate talking
            isAnimating = true;
            float talkDuration = message.Length * 0.05f; // Adjust based on message length
            float elapsed = 0f;
            
            while (elapsed < talkDuration)
            {
                elapsed += Time.deltaTime;
                float scale = 1f + Mathf.Sin(elapsed * talkAnimationSpeed * 10f) * 0.05f;
                transform.localScale = originalScale * scale;
                yield return null;
            }
            
            isAnimating = false;
            transform.localScale = originalScale;
            
            yield return new WaitForSeconds(5f);
            speechBubble.SetActive(false);
        }
    }
    
    public bool IsPlayerInRange()
    {
        return playerInRange;
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw interaction range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
