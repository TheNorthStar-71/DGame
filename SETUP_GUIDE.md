# Realms of Calder - Setup Guide

This guide will help you set up and run the Realms of Calder Unity project.

## Prerequisites

### Required Software
- **Unity 2022.3.21f1 LTS** or newer
- **Unity Hub** (for managing Unity installations)
- **Git** (for version control)

### System Requirements
- **Windows 10/11** or **macOS 10.15+** or **Ubuntu 18.04+**
- **8GB RAM** minimum (16GB recommended)
- **Graphics card** with DirectX 11 or OpenGL 4.1 support
- **5GB free disk space**

## Installation Steps

### 1. Install Unity Hub
1. Download Unity Hub from [unity.com](https://unity.com/download)
2. Install Unity Hub on your system
3. Create a Unity account if you don't have one

### 2. Install Unity 2022.3.21f1
1. Open Unity Hub
2. Go to "Installs" tab
3. Click "Add" button
4. Select Unity 2022.3.21f1 LTS
5. Add the following modules:
   - **Universal Render Pipeline**
   - **Input System**
   - **TextMeshPro**
   - **Cinemachine** (optional, for advanced camera control)

### 3. Clone the Project
```bash
git clone <repository-url>
cd DGame
```

### 4. Open Project in Unity
1. Open Unity Hub
2. Click "Open" button
3. Select the project folder
4. Choose Unity 2022.3.21f1 when prompted

## Project Structure

```
Assets/
├── Game/
│   ├── Scripts/
│   │   ├── Core/           # Core game systems
│   │   ├── Player/         # Player controller and abilities
│   │   ├── Interaction/    # Interaction system
│   │   ├── Quests/         # Quest system
│   │   ├── Dialog/         # Dialog system
│   │   ├── UI/             # User interface
│   │   ├── World/          # World objects and prefabs
│   │   └── Utilities/      # Utility scripts
│   ├── Art/                # Art assets
│   ├── Audio/              # Audio files
│   ├── Data/               # JSON data files
│   └── Scenes/             # Unity scenes
├── Packages/               # Unity packages
└── ProjectSettings/        # Unity project settings
```

## First Run Setup

### 1. Import Required Packages
The project should automatically import required packages. If not:
1. Go to Window > Package Manager
2. Install the following packages:
   - Universal RP
   - Input System
   - TextMeshPro
   - Cinemachine

### 2. Configure Input System
1. Go to Edit > Project Settings > Input System
2. Click "Create Actions Asset"
3. Set up the following actions:
   - Move (2D Vector)
   - Look (2D Vector)
   - Jump (Button)
   - Sprint (Button)
   - Interact (Button)
   - Ability (Button)
   - Pause (Button)

### 3. Set Up Scenes
1. Open the Scenes folder in Assets/Game/Scenes/
2. Create the following scenes:
   - MainMenu
   - VillageHub
   - Realm_Ember
   - Realm_Tides
   - Realm_Zephyr
   - Realm_Stone
   - Credits

### 4. Configure Build Settings
1. Go to File > Build Settings
2. Add all scenes to the build
3. Set MainMenu as the first scene
4. Select target platform (Windows/macOS/Linux)

## Game Setup

### 1. Create Player Prefab
1. Create a new GameObject named "Player"
2. Add CharacterController component
3. Add PlayerController script
4. Add PlayerAbilityManager script
5. Add AbilityEmberDash script
6. Create a capsule mesh for the player
7. Save as prefab in Assets/Game/Prefabs/

### 2. Set Up Camera
1. Create a new GameObject named "Main Camera"
2. Add OrbitCamera script
3. Set the player as the target
4. Configure camera settings

### 3. Create Game Manager
1. Create a new GameObject named "GameManager"
2. Add GameManager script
3. Add SaveSystem script
4. Add SceneLoader script
5. Add InputManager script
6. Configure all references

### 4. Set Up UI
1. Create Canvas (UI > Canvas)
2. Add HUDController script
3. Create UI panels for:
   - Quest tracker
   - Interaction prompts
   - Ability cooldowns
   - Health/status

## Running the Game

### 1. Test in Editor
1. Open the MainMenu scene
2. Press Play in Unity Editor
3. Test navigation and interactions
4. Check console for any errors

### 2. Build and Test
1. Go to File > Build Settings
2. Select target platform
3. Click "Build"
4. Test the built executable

## Troubleshooting

### Common Issues

#### Missing Scripts
- Ensure all scripts are in the correct folders
- Check for compilation errors in Console
- Verify script names match class names

#### Input Not Working
- Check Input System package is installed
- Verify Input Actions are configured
- Test input in Input Debugger

#### Scene Loading Issues
- Ensure all scenes are added to Build Settings
- Check scene names match script references
- Verify SceneLoader is properly configured

#### Save/Load Not Working
- Check file permissions in build directory
- Verify SaveSystem is attached to GameManager
- Test save path in Application.persistentDataPath

### Performance Issues
- Reduce graphics quality in Project Settings
- Optimize lighting and shadows
- Check for memory leaks in profiler

## Development Workflow

### 1. Adding New Content
1. **Dialogs**: Edit JSON files in Assets/Game/Data/
2. **Quests**: Add to quests.json or create programmatically
3. **Abilities**: Inherit from PlayerAbilityBase
4. **World Objects**: Inherit from Interactable

### 2. Testing
1. Test in Unity Editor first
2. Build and test on target platform
3. Check for platform-specific issues
4. Verify save/load functionality

### 3. Debugging
1. Use Unity Console for error messages
2. Enable debug logging in scripts
3. Use Unity Profiler for performance
4. Test with different input devices

## Build Instructions

### Automated Build
```bash
./build.sh
```

### Manual Build
1. Open Unity
2. Go to File > Build Settings
3. Select target platform
4. Click "Build"
5. Choose output directory

### Build Targets
- **Windows**: .exe file
- **macOS**: .app bundle
- **Linux**: .x86_64 executable

## Next Steps

### For Players
1. Download the latest build
2. Extract and run the executable
3. Follow in-game instructions
4. Report bugs to the development team

### For Developers
1. Set up development environment
2. Read the code documentation
3. Follow the coding standards
4. Test thoroughly before committing

## Support

If you encounter issues:
1. Check this setup guide
2. Review the README.md file
3. Check Unity documentation
4. Contact the development team

## Version History

- **v1.0.0**: Initial release with Ember realm
- **v1.1.0**: Added Tides, Zephyr, and Stone realms (planned)
- **v1.2.0**: Enhanced UI and audio (planned) 