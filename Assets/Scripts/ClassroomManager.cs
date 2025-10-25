using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassroomManager : MonoBehaviour
{
    [Header("Classroom Settings")]
    public GameObject classroomModel;
    public Transform[] avatarSpawnPoints;
    public GameObject avatarPrefab;
    
    [Header("Avatar Configuration")]
    public List<AvatarConfig> avatarConfigs = new List<AvatarConfig>();
    
    [Header("Camera Settings")]
    public Camera mainCamera;
    public float cameraSpeed = 5f;
    public float mouseSensitivity = 2f;
    public float minYAngle = -60f;
    public float maxYAngle = 60f;
    
    private List<AIAvatar> spawnedAvatars = new List<AIAvatar>();
    private float rotationX = 0f;
    
    [System.Serializable]
    public class AvatarConfig
    {
        public string name;
        public string role;
        public Color color;
        public Vector3 position;
        public Vector3 rotation;
    }
    
    void Start()
    {
        InitializeClassroom();
        SpawnAvatars();
        SpawnStudents();
        SetupCamera();
        RemoveSkybox();
    }
    
    void RemoveSkybox()
    {
        // Remove the skybox to prevent background showing
        RenderSettings.skybox = null;
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.2f, 0.2f, 0.25f); // Dark blue-gray
        
        // Add proper lighting
        SetupLighting();
    }
    
    void SetupLighting()
    {
        // Set ambient light for overall brightness
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.65f); // Soft white-blue
        
        // Create main directional light (sun)
        GameObject lightObj = new GameObject("Main Light");
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.95f, 0.9f); // Warm white
        light.intensity = 0.8f;
        light.shadows = LightShadows.Soft;
        lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
        
        // Create ceiling lights
        CreateCeilingLight(new Vector3(0, 7.5f, 15), 15f);
        CreateCeilingLight(new Vector3(0, 7.5f, 0), 15f);
        CreateCeilingLight(new Vector3(0, 7.5f, -15), 15f);
    }
    
    void CreateCeilingLight(Vector3 position, float range)
    {
        GameObject lightObj = new GameObject("Ceiling Light");
        lightObj.transform.position = position;
        
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.98f, 0.95f); // Warm white
        light.intensity = 1.5f;
        light.range = range;
        light.shadows = LightShadows.Soft;
    }
    
    void InitializeClassroom()
    {
        // If no classroom model is assigned, create a simple floor
        if (classroomModel == null)
        {
            CreateSimpleClassroom();
        }
        
        // Setup default avatar configurations if none exist
        if (avatarConfigs.Count == 0)
        {
            SetupDefaultAvatars();
        }
    }
    
    void CreateSimpleClassroom()
    {
        // Floor - SMALLER, more realistic size
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(6, 1, 6); // 60x60 units - comfortable size
        floor.GetComponent<Renderer>().material.color = new Color(0.85f, 0.82f, 0.75f); // Warmer floor
        
        // Walls - SMALLER and proper height
        CreateWall("Back Wall", new Vector3(0, 3.5f, -30), new Vector3(60, 7, 0.5f));
        CreateWall("Front Wall", new Vector3(0, 3.5f, 30), new Vector3(60, 7, 0.5f));
        CreateWall("Left Wall", new Vector3(-30, 3.5f, 0), new Vector3(0.5f, 7, 60));
        CreateWall("Right Wall", new Vector3(30, 3.5f, 0), new Vector3(0.5f, 7, 60));
        
        // Create whiteboard - adjusted for smaller classroom
        GameObject whiteboard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        whiteboard.name = "Whiteboard";
        whiteboard.transform.position = new Vector3(0, 3.5f, 29.5f); // Front wall
        whiteboard.transform.localScale = new Vector3(10, 4, 0.2f); // Proportional size
        whiteboard.GetComponent<Renderer>().material.color = Color.white;
        
        // Create whiteboard frame
        CreateWhiteboardFrame();
        
        // Create desks
        CreateDesks();
        
        // Add classroom decorations
        CreateClassroomDecorations();
        
        // Add ceiling
        CreateCeiling();
        
        // Add windows
        CreateWindows();
    }
    
    void CreateWall(string name, Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().material.color = new Color(0.9f, 0.9f, 0.85f);
    }
    
    private List<Vector3> deskPositions = new List<Vector3>();
    
    void CreateDesks()
    {
        int rows = 3;
        int columns = 3; // Fewer columns for better spacing
        float spacingX = 5f; // More space between columns
        float spacingZ = 5f; // More space between rows
        float startX = -(columns - 1) * spacingX / 2f;
        float startZ = 8f; // Start further back
        
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector3 position = new Vector3(startX + col * spacingX, 0.5f, startZ + row * spacingZ);
                CreateDesk(position);
                deskPositions.Add(position); // Store for student placement
            }
        }
    }
    
    void CreateDesk(Vector3 position)
    {
        GameObject desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
        desk.name = "Desk";
        desk.transform.position = position;
        desk.transform.localScale = new Vector3(1.5f, 1f, 1f);
        desk.GetComponent<Renderer>().material.color = new Color(0.6f, 0.4f, 0.2f);
    }
    
    void SetupDefaultAvatars()
    {
        avatarConfigs.Add(new AvatarConfig
        {
            name = "Professor Math",
            role = "Mathematics Teacher",
            color = new Color(0.2f, 0.4f, 0.8f),
            position = new Vector3(-8, 1, 20),
            rotation = new Vector3(0, 180, 0)
        });
        
        avatarConfigs.Add(new AvatarConfig
        {
            name = "Dr. Science",
            role = "Science Teacher",
            color = new Color(0.2f, 0.8f, 0.4f),
            position = new Vector3(0, 1, 20),
            rotation = new Vector3(0, 180, 0)
        });
        
        avatarConfigs.Add(new AvatarConfig
        {
            name = "Ms. History",
            role = "History Teacher",
            color = new Color(0.8f, 0.4f, 0.2f),
            position = new Vector3(8, 1, 20),
            rotation = new Vector3(0, 180, 0)
        });
    }
    
    void SpawnAvatars()
    {
        foreach (AvatarConfig config in avatarConfigs)
        {
            GameObject avatarObj = CreateAvatarObject(config);
            AIAvatar avatar = avatarObj.GetComponent<AIAvatar>();
            
            if (avatar != null)
            {
                avatar.avatarName = config.name;
                avatar.avatarRole = config.role;
                avatar.avatarColor = config.color;
                spawnedAvatars.Add(avatar);
            }
        }
    }
    
    GameObject CreateAvatarObject(AvatarConfig config)
    {
        // Create avatar body
        GameObject avatar = new GameObject(config.name);
        avatar.transform.position = config.position;
        avatar.transform.eulerAngles = config.rotation;
        
        // Create body (capsule)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.parent = avatar.transform;
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(1, 1.5f, 1);
        body.GetComponent<Renderer>().material.color = config.color;
        
        // Create head (sphere)
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.parent = avatar.transform;
        head.transform.localPosition = new Vector3(0, 2, 0);
        head.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
        head.GetComponent<Renderer>().material.color = new Color(1f, 0.9f, 0.8f);
        
        // Create eyes
        CreateEye(avatar.transform, new Vector3(-0.2f, 2.2f, 0.35f));
        CreateEye(avatar.transform, new Vector3(0.2f, 2.2f, 0.35f));
        
        // DON'T create name tag - it blocks the view
        // GameObject nameTagCanvas = CreateNameTag(avatar.transform, config.name, config.role);
        
        // Create speech bubble canvas (still useful for responses)
        GameObject speechBubble = CreateSpeechBubble(avatar.transform);
        
        // Add AI Avatar component
        AIAvatar aiAvatar = avatar.AddComponent<AIAvatar>();
        aiAvatar.avatarName = config.name;
        aiAvatar.avatarRole = config.role;
        aiAvatar.avatarColor = config.color;
        // No name tag - removed to prevent blocking view
        aiAvatar.nameTagCanvas = null;
        aiAvatar.nameTagText = null;
        aiAvatar.speechBubble = speechBubble;
        aiAvatar.speechBubbleText = speechBubble.GetComponentInChildren<UnityEngine.UI.Text>();
        
        return avatar;
    }
    
    void CreateEye(Transform parent, Vector3 localPosition)
    {
        GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eye.name = "Eye";
        eye.transform.parent = parent;
        eye.transform.localPosition = localPosition;
        eye.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
        eye.GetComponent<Renderer>().material.color = Color.black;
    }
    
    GameObject CreateNameTag(Transform parent, string name, string role)
    {
        GameObject canvasObj = new GameObject("NameTag");
        canvasObj.transform.parent = parent;
        canvasObj.transform.localPosition = new Vector3(0, 3.5f, 0);
        
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        RectTransform rectTransform = canvasObj.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(150, 60); // Smaller size
        rectTransform.localScale = new Vector3(0.005f, 0.005f, 0.005f); // Much smaller scale
        
        // Create background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.parent = canvasObj.transform;
        UnityEngine.UI.Image bg = bgObj.AddComponent<UnityEngine.UI.Image>();
        bg.color = new Color(0, 0, 0, 0.7f);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        // Create text
        GameObject textObj = new GameObject("Text");
        textObj.transform.parent = canvasObj.transform;
        UnityEngine.UI.Text text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.text = name + "\n" + role;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 24; // Larger font but smaller canvas scale = readable size
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontStyle = FontStyle.Bold;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        return canvasObj;
    }
    
    GameObject CreateSpeechBubble(Transform parent)
    {
        GameObject canvasObj = new GameObject("SpeechBubble");
        canvasObj.transform.parent = parent;
        canvasObj.transform.localPosition = new Vector3(0, 4.5f, 0);
        
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        RectTransform rectTransform = canvasObj.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(250, 120);
        rectTransform.localScale = new Vector3(0.006f, 0.006f, 0.006f); // Smaller scale
        
        // Create background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.parent = canvasObj.transform;
        UnityEngine.UI.Image bg = bgObj.AddComponent<UnityEngine.UI.Image>();
        bg.color = new Color(1f, 1f, 1f, 0.95f);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        // Create text
        GameObject textObj = new GameObject("Text");
        textObj.transform.parent = canvasObj.transform;
        UnityEngine.UI.Text text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.text = "";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 12;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.black;
        
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.05f, 0.05f);
        textRect.anchorMax = new Vector2(0.95f, 0.95f);
        textRect.sizeDelta = Vector2.zero;
        
        canvasObj.SetActive(false);
        return canvasObj;
    }
    
    void SetupCamera()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0, 2, -5);
            mainCamera.transform.rotation = Quaternion.Euler(10, 0, 0);
        }
    }
    
    void Update()
    {
        HandleCameraMovement();
    }
    
    void HandleCameraMovement()
    {
        if (mainCamera == null) return;
        
        // WASD movement
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        Vector3 movement = mainCamera.transform.right * horizontal + mainCamera.transform.forward * vertical;
        movement.y = 0;
        mainCamera.transform.position += movement * cameraSpeed * Time.deltaTime;
        
        // Mouse look (hold right mouse button)
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, minYAngle, maxYAngle);
            
            mainCamera.transform.localRotation = Quaternion.Euler(rotationX, mainCamera.transform.localEulerAngles.y + mouseX, 0);
        }
        
        // Up/Down movement
        if (Input.GetKey(KeyCode.Space))
        {
            mainCamera.transform.position += Vector3.up * cameraSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            mainCamera.transform.position += Vector3.down * cameraSpeed * Time.deltaTime;
        }
    }
    
    void SpawnStudents()
    {
        string[] studentNames = { "Alex", "Emma", "Noah", "Olivia", "Liam", "Sophia", "Mason", "Ava", "Lucas", "Isabella", "Ethan", "Mia" };
        Color[] studentColors = {
            new Color(0.8f, 0.6f, 0.4f), // Tan
            new Color(0.9f, 0.7f, 0.5f), // Light tan
            new Color(0.7f, 0.5f, 0.3f), // Brown
            new Color(0.85f, 0.65f, 0.45f) // Medium tan
        };
        
        for (int i = 0; i < deskPositions.Count && i < studentNames.Length; i++)
        {
            Vector3 deskPos = deskPositions[i];
            Vector3 studentPos = new Vector3(deskPos.x, 1.5f, deskPos.z + 0.5f); // Behind desk
            
            CreateStudent(studentNames[i], studentPos, studentColors[i % studentColors.Length]);
        }
    }
    
    void CreateStudent(string name, Vector3 position, Color skinColor)
    {
        GameObject student = new GameObject("Student_" + name);
        student.transform.position = position;
        
        // Body (smaller capsule)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.parent = student.transform;
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(0.6f, 0.8f, 0.6f);
        
        // Random shirt color
        Color[] shirtColors = {
            new Color(0.3f, 0.5f, 0.8f), // Blue
            new Color(0.8f, 0.3f, 0.3f), // Red
            new Color(0.3f, 0.7f, 0.3f), // Green
            new Color(0.7f, 0.5f, 0.8f), // Purple
            new Color(0.9f, 0.7f, 0.2f)  // Yellow
        };
        body.GetComponent<Renderer>().material.color = shirtColors[UnityEngine.Random.Range(0, shirtColors.Length)];
        
        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.parent = student.transform;
        head.transform.localPosition = new Vector3(0, 1.2f, 0);
        head.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        head.GetComponent<Renderer>().material.color = skinColor;
        
        // Eyes
        CreateStudentEye(student.transform, new Vector3(-0.1f, 1.3f, 0.2f));
        CreateStudentEye(student.transform, new Vector3(0.1f, 1.3f, 0.2f));
        
        // Hair (small sphere on top)
        GameObject hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hair.name = "Hair";
        hair.transform.parent = student.transform;
        hair.transform.localPosition = new Vector3(0, 1.45f, 0);
        hair.transform.localScale = new Vector3(0.55f, 0.3f, 0.55f);
        
        Color[] hairColors = { Color.black, new Color(0.3f, 0.2f, 0.1f), new Color(0.8f, 0.6f, 0.2f), new Color(0.5f, 0.3f, 0.1f) };
        hair.GetComponent<Renderer>().material.color = hairColors[UnityEngine.Random.Range(0, hairColors.Length)];
        
        // Make student face forward
        student.transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    
    void CreateStudentEye(Transform parent, Vector3 localPosition)
    {
        GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eye.name = "Eye";
        eye.transform.parent = parent;
        eye.transform.localPosition = localPosition;
        eye.transform.localScale = new Vector3(0.08f, 0.08f, 0.08f);
        eye.GetComponent<Renderer>().material.color = Color.black;
    }
    
    void CreateWhiteboardFrame()
    {
        // Top frame - adjusted for smaller classroom
        CreateFramePiece("Frame_Top", new Vector3(0, 5.7f, 29.4f), new Vector3(10.5f, 0.2f, 0.1f));
        // Bottom frame
        CreateFramePiece("Frame_Bottom", new Vector3(0, 1.3f, 29.4f), new Vector3(10.5f, 0.2f, 0.1f));
        // Left frame
        CreateFramePiece("Frame_Left", new Vector3(-5.2f, 3.5f, 29.4f), new Vector3(0.2f, 4.4f, 0.1f));
        // Right frame
        CreateFramePiece("Frame_Right", new Vector3(5.2f, 3.5f, 29.4f), new Vector3(0.2f, 4.4f, 0.1f));
    }
    
    void CreateFramePiece(string name, Vector3 position, Vector3 scale)
    {
        GameObject frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frame.name = name;
        frame.transform.position = position;
        frame.transform.localScale = scale;
        frame.GetComponent<Renderer>().material.color = new Color(0.3f, 0.2f, 0.1f); // Dark brown
    }
    
    void CreateCeiling()
    {
        GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ceiling.name = "Ceiling/Roof";
        ceiling.transform.position = new Vector3(0, 7, 0); // Proper height
        ceiling.transform.rotation = Quaternion.Euler(180, 0, 0);
        ceiling.transform.localScale = new Vector3(6, 1, 6); // Match floor size
        ceiling.GetComponent<Renderer>().material.color = new Color(0.95f, 0.95f, 0.95f);
        
        // Add ceiling border/trim for better definition
        CreateCeilingTrim();
    }
    
    void CreateCeilingTrim()
    {
        Color trimColor = new Color(0.85f, 0.85f, 0.85f);
        
        // Front trim
        CreateTrimPiece("Ceiling_Trim_Front", new Vector3(0, 6.9f, 30), new Vector3(60, 0.2f, 0.5f), trimColor);
        // Back trim
        CreateTrimPiece("Ceiling_Trim_Back", new Vector3(0, 6.9f, -30), new Vector3(60, 0.2f, 0.5f), trimColor);
        // Left trim
        CreateTrimPiece("Ceiling_Trim_Left", new Vector3(-30, 6.9f, 0), new Vector3(0.5f, 0.2f, 60), trimColor);
        // Right trim
        CreateTrimPiece("Ceiling_Trim_Right", new Vector3(30, 6.9f, 0), new Vector3(0.5f, 0.2f, 60), trimColor);
    }
    
    void CreateTrimPiece(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trim.name = name;
        trim.transform.position = position;
        trim.transform.localScale = scale;
        trim.GetComponent<Renderer>().material.color = color;
    }
    
    void CreateWindows()
    {
        // Left wall windows - adjusted for smaller classroom
        for (int i = 0; i < 3; i++)
        {
            CreateWindow(new Vector3(-29.9f, 3.5f, -15 + i * 15), new Vector3(0.1f, 2.5f, 3.5f), Quaternion.Euler(0, 90, 0));
        }
        
        // Right wall windows - adjusted for smaller classroom
        for (int i = 0; i < 3; i++)
        {
            CreateWindow(new Vector3(29.9f, 3.5f, -15 + i * 15), new Vector3(0.1f, 2.5f, 3.5f), Quaternion.Euler(0, 90, 0));
        }
    }
    
    void CreateWindow(Vector3 position, Vector3 scale, Quaternion rotation)
    {
        GameObject window = GameObject.CreatePrimitive(PrimitiveType.Cube);
        window.name = "Window";
        window.transform.position = position;
        window.transform.localScale = scale;
        window.transform.rotation = rotation;
        window.GetComponent<Renderer>().material.color = new Color(0.7f, 0.85f, 1f, 0.5f); // Light blue glass
    }
    
    void CreateClassroomDecorations()
    {
        // Clock on front wall
        CreateClock(new Vector3(7, 5f, 29.3f));
        
        // Bookshelves on back wall - INTERACTIVE
        CreateInteractiveBookshelf(new Vector3(-15, 1.5f, -29.5f));
        CreateInteractiveBookshelf(new Vector3(-10, 1.5f, -29.5f));
        CreateInteractiveBookshelf(new Vector3(10, 1.5f, -29.5f));
        CreateInteractiveBookshelf(new Vector3(15, 1.5f, -29.5f));
        
        // Teacher's desk - INTERACTIVE
        CreateInteractiveTeacherDesk(new Vector3(-8, 0.5f, 26));
        
        // Bulletin board
        CreateBulletinBoard(new Vector3(-6, 3.5f, 29.3f));
        
        // Filing cabinet - INTERACTIVE
        CreateFilingCabinet(new Vector3(25, 1f, 26));
        
        // Globe - INTERACTIVE
        CreateGlobe(new Vector3(8, 1.5f, 26));
        
        // Trash bin
        CreateTrashBin(new Vector3(-25, 0.3f, -25));
        
        // Computer on teacher desk
        CreateComputer(new Vector3(-8, 1.2f, 26));
    }
    
    void CreateClock(Vector3 position)
    {
        GameObject clock = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        clock.name = "Clock";
        clock.transform.position = position;
        clock.transform.rotation = Quaternion.Euler(90, 0, 0);
        clock.transform.localScale = new Vector3(0.5f, 0.05f, 0.5f);
        clock.GetComponent<Renderer>().material.color = Color.white;
    }
    
    void CreateInteractiveBookshelf(Vector3 position)
    {
        GameObject shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shelf.name = "Bookshelf_Interactive";
        shelf.transform.position = position;
        shelf.transform.localScale = new Vector3(3, 3, 0.5f);
        shelf.GetComponent<Renderer>().material.color = new Color(0.4f, 0.3f, 0.2f);
        // Tag removed - can be added manually in Unity if needed
        
        // Add books on shelves
        for (int i = 0; i < 5; i++)
        {
            CreateBook(shelf.transform, new Vector3(-1 + i * 0.5f, 0.5f, 0.3f), 
                      new Color(Random.Range(0.3f, 0.9f), Random.Range(0.3f, 0.9f), Random.Range(0.3f, 0.9f)));
            CreateBook(shelf.transform, new Vector3(-1 + i * 0.5f, 0f, 0.3f), 
                      new Color(Random.Range(0.3f, 0.9f), Random.Range(0.3f, 0.9f), Random.Range(0.3f, 0.9f)));
        }
    }
    
    void CreateBook(Transform parent, Vector3 localPos, Color color)
    {
        GameObject book = GameObject.CreatePrimitive(PrimitiveType.Cube);
        book.name = "Book";
        book.transform.parent = parent;
        book.transform.localPosition = localPos;
        book.transform.localScale = new Vector3(0.15f, 0.4f, 0.25f);
        book.GetComponent<Renderer>().material.color = color;
    }
    
    void CreateInteractiveTeacherDesk(Vector3 position)
    {
        GameObject desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
        desk.name = "TeacherDesk_Interactive";
        desk.transform.position = position;
        desk.transform.localScale = new Vector3(3, 1.2f, 1.5f);
        desk.GetComponent<Renderer>().material.color = new Color(0.5f, 0.35f, 0.2f);
        // Tag removed - can be added manually in Unity if needed
        
        // Add drawer handles
        CreateDrawer(desk.transform, new Vector3(-0.8f, -0.2f, 0.76f));
        CreateDrawer(desk.transform, new Vector3(0.8f, -0.2f, 0.76f));
    }
    
    void CreateDrawer(Transform parent, Vector3 localPos)
    {
        GameObject drawer = GameObject.CreatePrimitive(PrimitiveType.Cube);
        drawer.name = "Drawer";
        drawer.transform.parent = parent;
        drawer.transform.localPosition = localPos;
        drawer.transform.localScale = new Vector3(0.1f, 0.05f, 0.02f);
        drawer.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);
    }
    
    void CreateFilingCabinet(Vector3 position)
    {
        GameObject cabinet = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabinet.name = "FilingCabinet_Interactive";
        cabinet.transform.position = position;
        cabinet.transform.localScale = new Vector3(1, 2, 1);
        cabinet.GetComponent<Renderer>().material.color = new Color(0.6f, 0.6f, 0.6f);
        // Tag removed - can be added manually in Unity if needed
    }
    
    void CreateGlobe(Vector3 position)
    {
        GameObject globe = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        globe.name = "Globe_Interactive";
        globe.transform.position = position;
        globe.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        globe.GetComponent<Renderer>().material.color = new Color(0.3f, 0.5f, 0.8f);
        // Tag removed - can be added manually in Unity if needed
        
        // Stand
        GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stand.name = "Stand";
        stand.transform.parent = globe.transform;
        stand.transform.localPosition = new Vector3(0, -0.5f, 0);
        stand.transform.localScale = new Vector3(0.1f, 0.5f, 0.1f);
        stand.GetComponent<Renderer>().material.color = new Color(0.3f, 0.2f, 0.1f);
    }
    
    void CreateTrashBin(Vector3 position)
    {
        GameObject bin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bin.name = "TrashBin";
        bin.transform.position = position;
        bin.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
        bin.GetComponent<Renderer>().material.color = new Color(0.3f, 0.3f, 0.3f);
    }
    
    void CreateComputer(Vector3 position)
    {
        // Monitor
        GameObject monitor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        monitor.name = "Computer_Interactive";
        monitor.transform.position = position;
        monitor.transform.localScale = new Vector3(0.6f, 0.5f, 0.1f);
        monitor.GetComponent<Renderer>().material.color = new Color(0.2f, 0.2f, 0.2f);
        // Tag removed - can be added manually in Unity if needed
        
        // Screen
        GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
        screen.name = "Screen";
        screen.transform.parent = monitor.transform;
        screen.transform.localPosition = new Vector3(0, 0, -0.06f);
        screen.transform.localScale = new Vector3(0.9f, 0.85f, 0.01f);
        screen.GetComponent<Renderer>().material.color = new Color(0.1f, 0.3f, 0.5f);
    }
    
    void CreateBulletinBoard(Vector3 position)
    {
        GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "BulletinBoard";
        board.transform.position = position;
        board.transform.localScale = new Vector3(4, 2.5f, 0.1f);
        board.GetComponent<Renderer>().material.color = new Color(0.8f, 0.6f, 0.4f); // Cork color
    }
    
    public List<AIAvatar> GetAllAvatars()
    {
        return spawnedAvatars;
    }
}
