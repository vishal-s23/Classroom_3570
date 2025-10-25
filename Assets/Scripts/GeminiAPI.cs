using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class GeminiRequest
{
    public Content[] contents;
}

[System.Serializable]
public class Content
{
    public Part[] parts;
}

[System.Serializable]
public class Part
{
    public string text;
}

[System.Serializable]
public class GeminiResponse
{
    public Candidate[] candidates;
}

[System.Serializable]
public class Candidate
{
    public Content content;
}

public class GeminiAPI : MonoBehaviour
{
    private const string API_KEY = "AIzaSyCLqCaLiMpnIp5IWKyBGWzP36tzAIMR9Eo";
    private const string API_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=";
    
    public delegate void OnResponseReceived(string response);
    
    public void AskQuestion(string question, string avatarRole, OnResponseReceived callback)
    {
        StartCoroutine(SendRequest(question, avatarRole, callback));
    }
    
    IEnumerator SendRequest(string question, string avatarRole, OnResponseReceived callback)
    {
        // Create the request
        string systemPrompt = $"You are {avatarRole} in a virtual classroom. Answer the student's question in a helpful, educational, and friendly manner. Keep responses concise (2-3 sentences max).";
        string fullPrompt = systemPrompt + "\n\nStudent question: " + question;
        
        GeminiRequest requestData = new GeminiRequest
        {
            contents = new Content[]
            {
                new Content
                {
                    parts = new Part[]
                    {
                        new Part { text = fullPrompt }
                    }
                }
            }
        };
        
        string jsonData = JsonUtility.ToJson(requestData);
        
        // Create web request
        using (UnityWebRequest request = new UnityWebRequest(API_URL + API_KEY, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            
            // Send request
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    string responseText = request.downloadHandler.text;
                    GeminiResponse response = JsonUtility.FromJson<GeminiResponse>(responseText);
                    
                    if (response.candidates != null && response.candidates.Length > 0)
                    {
                        string answer = response.candidates[0].content.parts[0].text;
                        callback?.Invoke(answer);
                    }
                    else
                    {
                        callback?.Invoke("I'm having trouble understanding. Could you rephrase your question?");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError("Error parsing Gemini response: " + e.Message);
                    callback?.Invoke("I encountered an error processing your question. Please try again!");
                }
            }
            else
            {
                Debug.LogError("Gemini API Error: " + request.error);
                callback?.Invoke("I'm having connection issues. Please try again in a moment!");
            }
        }
    }
}
