using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Quick Setup Wizard for Virtual Classroom
/// This script helps you set up the virtual classroom in one click
/// </summary>
public class QuickSetup : EditorWindow
{
    [MenuItem("Virtual Classroom/Quick Setup")]
    static void ShowWindow()
    {
        QuickSetup window = (QuickSetup)EditorWindow.GetWindow(typeof(QuickSetup));
        window.titleContent = new GUIContent("Virtual Classroom Setup");
        window.Show();
    }

    void OnGUI()
    {
        GUILayout.Label("Virtual Classroom Quick Setup", EditorStyles.boldLabel);
        GUILayout.Space(10);

        GUILayout.Label("This wizard will set up your virtual classroom automatically.");
        GUILayout.Space(10);

        if (GUILayout.Button("Create Complete Classroom Scene", GUILayout.Height(40)))
        {
            CreateCompleteScene();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Add to Current Scene", GUILayout.Height(40)))
        {
            AddToCurrentScene();
        }

        GUILayout.Space(20);
        GUILayout.Label("Manual Setup Options:", EditorStyles.boldLabel);

        if (GUILayout.Button("Create Player Only"))
        {
            CreatePlayer();
        }

        if (GUILayout.Button("Create Classroom Manager Only"))
        {
            CreateClassroomManager();
        }

        if (GUILayout.Button("Create UI Manager Only"))
        {
            CreateUIManager();
        }

        GUILayout.Space(20);
        GUILayout.Label("Help & Documentation:", EditorStyles.boldLabel);

        if (GUILayout.Button("Open README"))
        {
            Application.OpenURL("file://" + Application.dataPath + "/README.md");
        }

        if (GUILayout.Button("Open Setup Guide"))
        {
            Application.OpenURL("file://" + Application.dataPath + "/../SETUP_GUIDE.txt");
        }
    }

    void CreateCompleteScene()
    {
        if (EditorUtility.DisplayDialog("Create New Scene?",
            "This will create a new scene with all components. Current scene will be saved. Continue?",
            "Yes", "Cancel"))
        {
            // Save current scene
            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

            // Create new scene
            Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Add all components
            AddToCurrentScene();

            // Save the scene
            string path = "Assets/Scenes/VirtualClassroom_Generated.unity";
            EditorSceneManager.SaveScene(newScene, path);

            EditorUtility.DisplayDialog("Success!",
                "Virtual Classroom scene created successfully!\n\nScene saved to: " + path +
                "\n\nPress Play to start!",
                "OK");
        }
    }

    void AddToCurrentScene()
    {
        CreatePlayer();
        CreateClassroomManager();
        CreateUIManager();

        EditorUtility.DisplayDialog("Success!",
            "Virtual Classroom components added to current scene!\n\n" +
            "Components added:\n" +
            "- Player with First Person Controller\n" +
            "- Classroom Manager\n" +
            "- UI Manager\n\n" +
            "Press Play to start!",
            "OK");
    }

    void CreatePlayer()
    {
        // Check if player already exists
        GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
        if (existingPlayer != null)
        {
            if (!EditorUtility.DisplayDialog("Player Exists",
                "A Player object already exists. Replace it?",
                "Yes", "Cancel"))
            {
                return;
            }
            DestroyImmediate(existingPlayer);
        }

        // Create player
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, -5);

        // Add CharacterController
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 1, 0);
        controller.radius = 0.5f;
        controller.height = 2f;

        // Add FirstPersonController
        player.AddComponent<FirstPersonController>();

        // Setup camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.SetParent(player.transform);
            mainCam.transform.localPosition = new Vector3(0, 1.6f, 0);
            mainCam.transform.localRotation = Quaternion.identity;
        }
        else
        {
            // Create new camera
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
            camObj.transform.SetParent(player.transform);
            camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
            camObj.transform.localRotation = Quaternion.identity;
        }

        Selection.activeGameObject = player;
        Debug.Log("Player created successfully!");
    }

    void CreateClassroomManager()
    {
        // Check if already exists
        ClassroomManager existing = FindObjectOfType<ClassroomManager>();
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("Manager Exists",
                "ClassroomManager already exists. Replace it?",
                "Yes", "Cancel"))
            {
                return;
            }
            DestroyImmediate(existing.gameObject);
        }

        GameObject manager = new GameObject("ClassroomManager");
        manager.AddComponent<ClassroomManager>();

        Selection.activeGameObject = manager;
        Debug.Log("ClassroomManager created successfully!");
    }

    void CreateUIManager()
    {
        // Check if already exists
        ClassroomUIManager existing = FindObjectOfType<ClassroomUIManager>();
        if (existing != null)
        {
            if (!EditorUtility.DisplayDialog("UI Manager Exists",
                "ClassroomUIManager already exists. Replace it?",
                "Yes", "Cancel"))
            {
                return;
            }
            DestroyImmediate(existing.gameObject);
        }

        GameObject uiManager = new GameObject("UIManager");
        uiManager.AddComponent<ClassroomUIManager>();

        Selection.activeGameObject = uiManager;
        Debug.Log("UIManager created successfully!");
    }
}
#endif
