using UnityEngine;
using UnityEngine.SceneManagement; // MANDATORY: This namespace handles scene operations

/// <summary>
/// Handles navigation between different scenes in the game.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    // The name of the scene to load (CharCustom as requested)
    private const string TargetSceneName = "CharCustom";

    /// <summary>
    /// Public method to load the Character Customization scene.
    /// This method is designed to be called by a Button's OnClick() event.
    /// </summary>
    public void LoadCharacterCustomizer()
    {
        // Check if the target scene name is valid before attempting to load
        if (Application.CanStreamedLevelBeLoaded(TargetSceneName))
        {
            Debug.Log($"Loading scene: {TargetSceneName}");
            // Load the scene by its name
            SceneManager.LoadScene(TargetSceneName);
        }
        else
        {
            // IMPORTANT: If this message appears, make sure the scene is added to File > Build Settings.
            Debug.LogError($"Scene '{TargetSceneName}' could not be loaded. Please ensure it is added to the Build Settings.");
        }
    }
}