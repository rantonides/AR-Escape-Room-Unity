using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Extensions;
using Firebase.Firestore;
using UnityEngine;
using UnityEngine.UI; // <-- Add this line to use UI components

public class FirebaseManager : MonoBehaviour
{
    // Public reference to the button in the scene.
    // We will drag our button here in the Unity Editor.
    public Button triggerPrinterButton;

    private FirebaseFirestore db;
    private bool isFirebaseInitialized = false;

    // --- IMPORTANT ---
    // Go to your Firestore console, copy the auto-generated ID for your
    // game document, and paste it here.
    private const string GameId = "ZvRL6O9cqoNzqQrzlTtr";

    void Start()
    {
        // Disable the button at the start so it can't be clicked before Firebase is ready.
        if (triggerPrinterButton != null)
        {
            triggerPrinterButton.interactable = false;
        }
        else
        {
            Debug.LogWarning("Trigger Printer Button is not assigned in the FirebaseManager inspector.");
        }

        // This function will initialize Firebase and set up our database connection.
        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                // Firebase is ready to use.
                db = FirebaseFirestore.DefaultInstance;
                isFirebaseInitialized = true;
                Debug.Log("Firebase has been initialized successfully.");

                // Now that Firebase is ready, enable the button.
                if (triggerPrinterButton != null)
                {
                    triggerPrinterButton.interactable = true;
                }
            }
            else
            {
                // Firebase failed to initialize.
                Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            }
        });
    }

    /// <summary>
    /// This is the public function that our UI Button will call.
    /// It updates the 'isPrinterTriggered' field in our game document.
    /// </summary>
    public void TriggerPrinter()
    {
        if (!isFirebaseInitialized)
        {
            Debug.LogError("Firebase is not initialized. Cannot trigger printer.");
            return;
        }

        if (string.IsNullOrEmpty(GameId) || GameId == "PASTE_YOUR_GAME_ID_HERE")
        {
            Debug.LogError("Game ID is not set in the FirebaseManager script. Please update it.");
            return;
        }

        Debug.Log($"Attempting to trigger printer for game: {GameId}...");

        // Get a reference to the specific game document.
        DocumentReference gameDocRef = db.Collection("games").Document(GameId);

        // We use a Dictionary to update a specific field within a map.
        // The key "gameState.isPrinterTriggered" uses dot notation to target the nested field.
        Dictionary<string, object> updates = new Dictionary<string, object>
        {
            { "gameState.isPrinterTriggered", true }
        };

        // Asynchronously update the document.
        gameDocRef.UpdateAsync(updates).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompletedSuccessfully)
            {
                Debug.Log("SUCCESS: 'isPrinterTriggered' flag has been set to true in Firestore.");
            }
            else
            {
                Debug.LogError($"ERROR: Failed to update Firestore document. {task.Exception}");
            }
        });
    }
}

