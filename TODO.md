# Realms of Calder - Development To-Do List

## Phase 1: Core Systems ✅ COMPLETED
- [x] GameManager singleton with scene management
- [x] SaveSystem with JSON serialization
- [x] EventBus for decoupled communication
- [x] InputManager with Unity Input System
- [x] SceneLoader with async loading
- [x] PlayerController with CharacterController movement
- [x] OrbitCamera with collision detection
- [x] Interaction system with IInteractable interface
- [x] Quest system with state management
- [x] Dialog system with JSON-driven conversations
- [x] Player ability system with Ember Dash
- [x] Basic UI system with HUD controller

## Phase 2: World Objects & Prefabs 🔄 IN PROGRESS
- [x] Brazier prefab with ignition system
- [x] Portal prefab with scene transitions
- [x] NPC class with dialog integration
- [x] Basic world prefabs (Brazier, Portal, NPC)
- [ ] Bramble prefab (burnable obstacles)
- [ ] MovingPlatform prefab
- [ ] TimedPlatform prefab
- [ ] BridgeSwitch prefab
- [ ] Heartforge prefab (quest objective)
- [ ] EmberCharm collectible prefab
- [ ] Shrine prefab (realm choice)

## Phase 3: Scenes & Level Design 📋 PENDING
- [ ] MainMenu scene
  - [ ] UI layout and design
  - [ ] New Game / Continue / Settings / Quit buttons
  - [ ] Background art and music
  - [ ] Settings menu (audio, graphics, controls)
- [ ] VillageHub scene
  - [ ] Terrain and environment
  - [ ] Elder NPC placement
  - [ ] Four realm NPCs (Ember, Tides, Zephyr, Stone)
  - [ ] Shrine for realm choice
  - [ ] Portal to Ember realm
  - [ ] Side quest cave entrance
  - [ ] Lighting and atmosphere
- [ ] Realm_Ember scene
  - [ ] Lava terrain and environment
  - [ ] Three brazier locations (quest step 1)
  - [ ] Rotating bridge puzzle (quest step 2)
  - [ ] Collapsing platforms (quest step 3)
  - [ ] Heartforge area with cutscene
  - [ ] Portal back to village
  - [ ] Ember realm lighting and effects
- [ ] Stub scenes for other realms
  - [ ] Realm_Tides (teaser content)
  - [ ] Realm_Zephyr (teaser content)
  - [ ] Realm_Stone (teaser content)
- [ ] Credits scene
  - [ ] Credits scroll
  - [ ] Return to main menu button

## Phase 4: UI System 📋 PENDING
- [ ] Dialog UI
  - [ ] Dialog panel with speaker name
  - [ ] Text display with typewriter effect
  - [ ] Choice buttons
  - [ ] Dialog portraits/avatars
- [ ] Quest UI
  - [ ] Quest tracker panel
  - [ ] Quest progress indicators
  - [ ] Quest completion notifications
- [ ] HUD improvements
  - [ ] Ability cooldown display
  - [ ] Interaction prompts
  - [ ] Health/status indicators
- [ ] Pause menu
  - [ ] Resume / Settings / Main Menu / Quit
  - [ ] Settings panel (audio, graphics, controls)
- [ ] Loading screen
  - [ ] Progress bar
  - [ ] Loading tips
  - [ ] Scene transition effects

## Phase 5: Audio System 📋 PENDING
- [ ] Audio Manager
  - [ ] Music system with crossfading
  - [ ] SFX system with 3D audio
  - [ ] Audio mixing and volume controls
- [ ] Music tracks
  - [ ] Main menu theme
  - [ ] Village hub ambient
  - [ ] Ember realm theme
  - [ ] Combat/tension music
  - [ ] Victory/completion music
- [ ] Sound effects
  - [ ] Footsteps (different surfaces)
  - [ ] Jump and landing sounds
  - [ ] Ember Dash ability sounds
  - [ ] Brazier ignition sounds
  - [ ] UI interaction sounds
  - [ ] Portal transition sounds
  - [ ] NPC voice lines

## Phase 6: Visual Effects 📋 PENDING
- [ ] Particle effects
  - [ ] Ember Dash trail
  - [ ] Brazier fire effects
  - [ ] Portal effects
  - [ ] Environment particles (embers, dust)
- [ ] Lighting effects
  - [ ] Dynamic lighting for braziers
  - [ ] Realm-specific lighting
  - [ ] Post-processing effects
- [ ] Materials and shaders
  - [ ] Ember realm materials
  - [ ] Glowing brazier materials
  - [ ] Portal materials
  - [ ] Simple URP shader graph

## Phase 7: Gameplay Content 📋 PENDING
- [ ] Complete quest implementation
  - [ ] Find Your Aspect quest (village)
  - [ ] Ember's Trial quest (complete)
  - [ ] Lost Ember Charm side quest
  - [ ] Quest rewards and progression
- [ ] Dialog content
  - [ ] Complete village dialog trees
  - [ ] Ember realm dialog
  - [ ] Realm-specific NPC responses
  - [ ] Quest-related dialog
- [ ] Puzzle mechanics
  - [ ] Brazier lighting puzzle
  - [ ] Bridge rotation puzzle
  - [ ] Platform timing puzzle
  - [ ] Realm-specific challenges

## Phase 8: Polish & Optimization 📋 PENDING
- [ ] Performance optimization
  - [ ] LOD system for distant objects
  - [ ] Occlusion culling
  - [ ] Texture compression
  - [ ] Audio compression
- [ ] Quality settings
  - [ ] Graphics quality presets
  - [ ] Performance vs quality options
  - [ ] Platform-specific optimizations
- [ ] Bug fixes and testing
  - [ ] Input system testing
  - [ ] Save/load testing
  - [ ] Cross-platform testing
  - [ ] Performance testing

## Phase 9: Build & Distribution 📋 PENDING
- [ ] Build configuration
  - [ ] Windows build settings
  - [ ] macOS build settings
  - [ ] Linux build settings
  - [ ] Build automation scripts
- [ ] Packaging
  - [ ] Installer creation
  - [ ] Asset bundling
  - [ ] Compression and optimization
- [ ] Distribution
  - [ ] Release notes
  - [ ] User documentation
  - [ ] Bug reporting system

## Phase 10: Future Content (Post v1.0) 📋 PLANNED
- [ ] Additional realms
  - [ ] Tides realm (Water Glide ability)
  - [ ] Zephyr realm (Updraft Leap ability)
  - [ ] Stone realm (Tremor Stomp ability)
- [ ] Enhanced abilities
  - [ ] Ability upgrades and progression
  - [ ] New ability combinations
  - [ ] Realm-specific mechanics
- [ ] Expanded story
  - [ ] Additional quests and NPCs
  - [ ] Story branching based on choices
  - [ ] Multiple endings
- [ ] Multiplayer features
  - [ ] Co-op gameplay
  - [ ] Shared world exploration
  - [ ] Competitive challenges

## Development Priorities

### High Priority (v1.0 Release)
1. Complete scene setup and level design
2. Implement UI system
3. Add audio system
4. Polish core gameplay
5. Build and test

### Medium Priority (v1.1)
1. Visual effects and polish
2. Performance optimization
3. Additional content
4. Bug fixes and improvements

### Low Priority (v1.2+)
1. Additional realms
2. Enhanced features
3. Multiplayer support
4. Platform expansion

## Current Status
- **Core Systems**: 100% Complete
- **World Objects**: 60% Complete
- **Scenes**: 0% Complete
- **UI System**: 30% Complete
- **Audio System**: 0% Complete
- **Visual Effects**: 0% Complete
- **Gameplay Content**: 40% Complete
- **Polish & Optimization**: 0% Complete
- **Build & Distribution**: 20% Complete

## Next Steps
1. Create Unity scenes and basic level design
2. Implement UI system for dialogs and quests
3. Add audio system and basic sound effects
4. Create visual effects for abilities and interactions
5. Test and polish core gameplay loop
6. Build and distribute v1.0 release

## Estimated Timeline
- **Phase 2-4**: 2-3 weeks
- **Phase 5-7**: 2-3 weeks
- **Phase 8-9**: 1-2 weeks
- **Total to v1.0**: 5-8 weeks 