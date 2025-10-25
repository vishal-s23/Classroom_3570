# Virtual Classroom - Feature Documentation

## 🎓 System Overview

The Virtual Classroom is a complete Unity-based educational environment featuring AI-powered teaching avatars that can interact with students through a natural question-and-answer system.

---

## 🤖 AI Avatar System

### Avatar Capabilities

Each AI avatar in the classroom has the following features:

#### 1. **Visual Representation**
- Procedurally generated 3D body (capsule + sphere head)
- Customizable colors per avatar
- Animated eyes
- Floating name tag with role information
- Speech bubble for responses

#### 2. **Behavioral Features**
- **Idle Animation**: Gentle bobbing motion when not interacting
- **Player Tracking**: Automatically faces the player when in range
- **Talking Animation**: Animated scaling during speech
- **Range Detection**: Detects when player is within interaction distance (default: 5 units)

#### 3. **Knowledge Base**
Each avatar has a built-in knowledge base covering:

**Mathematics Topics:**
- Algebra fundamentals
- Calculus concepts
- Geometry principles

**Science Topics:**
- Physics basics
- Chemistry fundamentals
- Biology concepts

**General Topics:**
- Greetings and social interaction
- Learning methodology
- Help and guidance
- Subject availability

#### 4. **Response System**
- Exact match detection
- Partial match fallback
- Context-aware responses
- Default helpful responses for unknown queries

---

## 🎮 Interaction System

### Player Controls

#### Movement
| Input | Action |
|-------|--------|
| W | Move Forward |
| A | Move Left |
| S | Move Backward |
| D | Move Right |
| Shift | Sprint/Run |
| Space | Jump |
| Mouse | Look Around |

#### Interaction
| Input | Action |
|-------|--------|
| E | Interact with Avatar |
| Enter | Submit Question |
| Escape | Close Panel / Unlock Cursor |

### Interaction Flow

1. **Approach Avatar** → Player walks within 5 units of an avatar
2. **Prompt Appears** → "Press E to talk to [Avatar Name]" shows at bottom
3. **Initiate Dialog** → Press E to open question panel
4. **Ask Question** → Type question and press Enter or click Ask
5. **Receive Answer** → Avatar responds with speech bubble and panel text
6. **Continue or Exit** → Ask more questions or press Escape to close

---

## 🏫 Classroom Environment

### Procedurally Generated Elements

The ClassroomManager automatically creates:

#### 1. **Floor**
- Large plane (50x50 units)
- Light gray color
- Serves as walking surface

#### 2. **Walls**
- Four walls enclosing the space
- Front, back, left, and right
- Beige/cream color
- 5 units tall

#### 3. **Whiteboard**
- Located at front of classroom
- 10 units wide, 4 units tall
- White surface for visual reference

#### 4. **Student Desks**
- 3 rows × 4 columns = 12 desks
- Wooden brown color
- Evenly spaced arrangement
- Positioned facing the front

#### 5. **Lighting**
- Directional light for ambient illumination
- Positioned above the classroom
- Warm color temperature

### Avatar Placement

Default avatar positions:
- **Professor Math**: Left side of front (x: -8, z: 20)
- **Dr. Science**: Center of front (x: 0, z: 20)
- **Ms. History**: Right side of front (x: 8, z: 20)

All avatars face the students (180° rotation).

---

## 🖥️ User Interface System

### UI Components

#### 1. **Question Panel**
A modal dialog that appears when interacting with an avatar.

**Elements:**
- **Title Bar**: Shows "Ask [Avatar Name]"
- **Input Field**: Text entry for questions
- **Answer Display**: Shows avatar's response
- **Ask Button**: Submits the question
- **Close Button**: Dismisses the panel

**Styling:**
- Dark semi-transparent background
- White text on dark panels
- Green Ask button
- Red Close button
- Centered on screen

#### 2. **Interaction Prompt**
A small banner at the bottom of the screen.

**Features:**
- Shows when near an avatar
- Displays avatar name
- Indicates interaction key (E)
- Auto-hides when panel is open

**Styling:**
- Black semi-transparent background
- White text
- Bottom-center position

---

## 🔧 Technical Architecture

### Script Components

#### AIAvatar.cs
**Purpose**: Individual avatar behavior and intelligence

**Key Methods:**
- `InitializeKnowledgeBase()`: Loads Q&A pairs
- `AnswerQuestion(string)`: Processes queries
- `ShowSpeechBubble()`: Visual feedback
- `FacePlayer()`: Orientation tracking
- `IdleAnimation()`: Passive movement

**Public Properties:**
- `avatarName`: Display name
- `avatarRole`: Job title
- `avatarColor`: Body color
- `interactionRange`: Detection radius

#### ClassroomManager.cs
**Purpose**: Environment setup and avatar spawning

**Key Methods:**
- `InitializeClassroom()`: Sets up environment
- `CreateSimpleClassroom()`: Generates geometry
- `SpawnAvatars()`: Creates avatar instances
- `CreateAvatarObject()`: Builds avatar prefab
- `HandleCameraMovement()`: Alternative camera control

**Public Properties:**
- `classroomModel`: Optional custom model
- `avatarConfigs`: Avatar setup data
- `cameraSpeed`: Movement speed
- `mouseSensitivity`: Look sensitivity

#### ClassroomUIManager.cs
**Purpose**: User interface management

**Key Methods:**
- `CreateUI()`: Generates UI elements
- `ShowQuestionPanel()`: Opens dialog
- `HideQuestionPanel()`: Closes dialog
- `OnAskButtonClicked()`: Processes input
- `UpdateInteractionPrompt()`: Updates hint

**Public Properties:**
- `questionPanel`: Main dialog reference
- `interactionPrompt`: Hint banner reference
- UI element references (buttons, text fields)

#### FirstPersonController.cs
**Purpose**: Player movement and camera control

**Key Methods:**
- `HandleMouseLook()`: Camera rotation
- `HandleMovement()`: Player locomotion
- `HandleCursorToggle()`: Cursor management

**Public Properties:**
- `walkSpeed`: Normal movement speed
- `runSpeed`: Sprint speed
- `jumpForce`: Jump strength
- `mouseSensitivity`: Look sensitivity
- `maxLookAngle`: Vertical look limit

---

## 🎨 Customization Guide

### Adding New Questions

Edit `AIAvatar.cs` → `InitializeKnowledgeBase()`:

```csharp
knowledgeBase.Add("what is python", "Python is a high-level programming language known for its simplicity and readability.");
```

### Creating New Avatars

Edit `ClassroomManager.cs` → `SetupDefaultAvatars()`:

```csharp
avatarConfigs.Add(new AvatarConfig
{
    name = "Prof. Code",
    role = "Computer Science Teacher",
    color = new Color(0.5f, 0.2f, 0.8f), // Purple
    position = new Vector3(15, 1, 20),
    rotation = new Vector3(0, 180, 0)
});
```

### Adjusting UI Colors

Edit `ClassroomUIManager.cs` → `CreateQuestionPanel()`:

```csharp
panelImage.color = new Color(0.1f, 0.1f, 0.15f, 0.95f); // Panel background
askButtonImage.color = new Color(0.2f, 0.6f, 0.2f); // Ask button
closeButtonImage.color = new Color(0.6f, 0.2f, 0.2f); // Close button
```

### Modifying Classroom Layout

Edit `ClassroomManager.cs` → `CreateDesks()`:

```csharp
int rows = 4; // Change number of rows
int columns = 5; // Change number of columns
float spacing = 3f; // Change spacing between desks
```

---

## 📊 Performance Considerations

### Optimization Features

1. **Efficient Rendering**
   - Simple geometric primitives
   - Minimal draw calls
   - No complex shaders

2. **Smart Updates**
   - Distance checks only when needed
   - UI updates only when visible
   - Animation only for active avatars

3. **Memory Management**
   - Dictionary-based knowledge storage
   - Reusable UI components
   - Pooled speech bubbles

### Recommended Settings

- **Target Platform**: PC/Mac
- **Graphics Quality**: Medium to High
- **Resolution**: 1920x1080 or higher
- **Frame Rate**: 60 FPS target
- **Physics Update**: Default (50 Hz)

---

## 🐛 Common Issues & Solutions

### Issue: Avatars Not Responding
**Cause**: Player not in range or UI not initialized
**Solution**: 
- Get closer to avatar (within 5 units)
- Check UIManager exists in scene
- Verify scripts are enabled

### Issue: Can't Move Camera
**Cause**: Cursor not locked or controller missing
**Solution**:
- Press Escape to lock cursor
- Check FirstPersonController is attached
- Verify Camera is child of Player

### Issue: Questions Return Default Response
**Cause**: Question not in knowledge base
**Solution**:
- Try simpler questions ("hello", "help")
- Check spelling
- Add custom questions to knowledge base

### Issue: UI Appears Behind Objects
**Cause**: Canvas render mode incorrect
**Solution**:
- Canvas should be "Screen Space - Overlay"
- Check Canvas sorting order
- Verify no other canvases interfering

---

## 🚀 Advanced Features

### Potential Extensions

1. **Voice Recognition**
   - Integrate speech-to-text API
   - Voice commands for navigation
   - Audio responses from avatars

2. **Machine Learning Integration**
   - Connect to GPT API for dynamic responses
   - Sentiment analysis for student engagement
   - Adaptive difficulty based on questions

3. **Multiplayer Support**
   - Network avatar synchronization
   - Shared classroom sessions
   - Collaborative learning activities

4. **VR Compatibility**
   - VR controller support
   - Room-scale tracking
   - Immersive interactions

5. **Assessment System**
   - Quiz generation
   - Progress tracking
   - Performance analytics

6. **Content Management**
   - External knowledge base files
   - Dynamic content loading
   - Subject-specific modules

---

## 📚 Learning Resources

### Unity Concepts Used

- **GameObjects & Components**: Scene hierarchy
- **Transform System**: Position, rotation, scale
- **Physics**: CharacterController, collision
- **UI System**: Canvas, panels, buttons
- **Input System**: Keyboard and mouse
- **Scripting**: C# MonoBehaviour
- **Coroutines**: Async animations
- **Collections**: Dictionaries, Lists

### Best Practices Demonstrated

- **Separation of Concerns**: Each script has specific purpose
- **Modularity**: Components can work independently
- **Reusability**: Generic systems for multiple avatars
- **User Feedback**: Visual and textual responses
- **Error Handling**: Null checks and fallbacks
- **Documentation**: Commented code and guides

---

## 📝 Version History

### Version 1.0 (Current)
- Initial release
- Three AI avatars with knowledge bases
- Complete classroom environment
- Interactive Q&A system
- First-person controller
- Full UI system
- Quick setup wizard

### Planned Updates
- Version 1.1: Voice support
- Version 1.2: More subjects
- Version 1.3: Assessment tools
- Version 2.0: Multiplayer

---

## 🤝 Contributing

To extend this project:

1. **Add Knowledge**: Expand avatar knowledge bases
2. **Create Subjects**: Add specialized teaching avatars
3. **Improve UI**: Enhance visual design
4. **Add Features**: Implement new interactions
5. **Optimize**: Improve performance
6. **Document**: Update guides and comments

---

## 📄 License

This project is created for educational purposes.
Feel free to modify and extend for learning and teaching applications.

---

**For questions, issues, or suggestions, refer to the README.md or script comments.**
