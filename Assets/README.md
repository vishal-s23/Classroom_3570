# Virtual Classroom with AI-Powered Avatars

## Overview
This is a fully functional virtual classroom environment with AI-powered teaching avatars that can interact with students and answer questions in real-time.

## Features

### 1. **AI-Powered Avatars**
- Three intelligent teaching avatars:
  - **Professor Math** - Mathematics Teacher (Blue)
  - **Dr. Science** - Science Teacher (Green)
  - **Ms. History** - History Teacher (Orange)
- Each avatar has a knowledge base and can answer subject-specific questions
- Avatars feature:
  - Idle animations (gentle bobbing)
  - Talking animations when responding
  - Name tags that always face the player
  - Speech bubbles for visual feedback

### 2. **Interactive Q&A System**
- Walk up to any avatar (within 5 units)
- Press **E** to initiate conversation
- Type your question in the input field
- Receive instant AI-generated responses
- Questions can be about:
  - Mathematics (algebra, calculus, geometry)
  - Science (physics, chemistry, biology)
  - General learning topics
  - Greetings and help

### 3. **Immersive Classroom Environment**
- Procedurally generated classroom with:
  - Floor and walls
  - Whiteboard at the front
  - Student desks arranged in rows
  - Proper lighting
- Can also use your imported classroom model (uploads_files_3879509_class+room.fbx)

### 4. **First-Person Controls**
- **WASD** - Move around
- **Mouse** - Look around (hold right-click or locked cursor)
- **Shift** - Run
- **Space** - Jump
- **E** - Interact with avatars
- **Escape** - Toggle cursor lock / Close UI panels
- **Enter** - Submit question (when panel is open)

## Setup Instructions

### Method 1: Using the New Scene (Recommended)
1. Open Unity Hub
2. Open the Classroom_3570 project
3. In the Project window, navigate to `Assets/Scenes/`
4. Double-click `VirtualClassroom.unity` to open the scene
5. Click the Play button to start

### Method 2: Adding to Existing Scene
1. Open your existing scene in Unity
2. Create an empty GameObject and name it "ClassroomManager"
3. Add the `ClassroomManager.cs` script to it
4. Create another empty GameObject and name it "UIManager"
5. Add the `ClassroomUIManager.cs` script to it
6. Create a Player GameObject:
   - Add a CharacterController component
   - Add the `FirstPersonController.cs` script
   - Add a Camera as a child object
   - Tag it as "Player"
7. Click Play

### Method 3: Using Your Imported Classroom Model
1. Follow Method 1 or 2
2. In the Hierarchy, find the "ClassroomManager" GameObject
3. In the Inspector, drag your classroom FBX model to the "Classroom Model" field
4. The avatars will spawn in the default positions
5. Adjust avatar positions in the Inspector if needed

## Script Components

### AIAvatar.cs
- Manages individual avatar behavior
- Handles question-answering logic
- Controls animations and visual feedback
- Manages interaction range detection

### ClassroomManager.cs
- Spawns and configures all avatars
- Creates the classroom environment
- Manages camera movement (if not using FirstPersonController)
- Coordinates avatar configurations

### ClassroomUIManager.cs
- Creates and manages the UI system
- Handles question panel display
- Shows interaction prompts
- Processes user input

### FirstPersonController.cs
- Provides smooth first-person movement
- Handles mouse look controls
- Includes jumping and running
- Manages cursor locking

## Customization

### Adding More Questions
Edit `AIAvatar.cs` in the `InitializeKnowledgeBase()` method:
```csharp
knowledgeBase.Add("your question", "your answer");
```

### Changing Avatar Appearance
In `ClassroomManager.cs`, modify the `SetupDefaultAvatars()` method:
```csharp
avatarConfigs.Add(new AvatarConfig
{
    name = "Your Avatar Name",
    role = "Your Role",
    color = new Color(r, g, b),
    position = new Vector3(x, y, z),
    rotation = new Vector3(0, 180, 0)
});
```

### Adjusting Interaction Range
Select any avatar in the scene and modify the "Interaction Range" value in the Inspector.

### Modifying Movement Speed
Select the Player GameObject and adjust:
- Walk Speed
- Run Speed
- Jump Force
- Mouse Sensitivity

## Knowledge Base Topics

The AI avatars can currently answer questions about:
- **Mathematics**: Algebra, Calculus, Geometry
- **Science**: Physics, Chemistry, Biology
- **General**: Greetings, Help, Learning tips
- **Classroom**: Teaching methods, Available subjects

## Troubleshooting

### Avatars not appearing
- Make sure ClassroomManager script is in the scene
- Check that the script is enabled in the Inspector

### Can't move the camera
- Ensure the Player GameObject has the FirstPersonController script
- Check that the Main Camera is a child of the Player
- Try pressing Escape to lock the cursor

### UI not showing
- Verify UIManager GameObject exists in the scene
- Check that ClassroomUIManager script is attached and enabled
- Make sure you're within interaction range (5 units) of an avatar

### Questions not working
- Ensure you're pressing E when near an avatar
- Check that the question panel appears
- Try asking simpler questions like "hello" or "help"

## Future Enhancements

Potential additions:
- Voice recognition for questions
- More detailed avatar animations
- Additional subject areas
- Multiplayer support
- VR compatibility
- Save/load conversation history
- Quiz and assessment system
- Whiteboard interaction
- Student avatars

## Technical Details

- **Unity Version**: Compatible with Unity 2018.4 and above
- **Rendering**: Standard rendering pipeline
- **Physics**: Uses CharacterController for player movement
- **UI**: Unity UI (uGUI) system
- **Scripts**: C# MonoBehaviour classes

## Credits

Created for educational purposes to demonstrate:
- AI-powered NPC interactions
- Unity UI system implementation
- First-person controller mechanics
- Procedural environment generation
- Question-answering systems

---

**Enjoy your virtual classroom experience!**

For questions or issues, please refer to the script comments or Unity documentation.
