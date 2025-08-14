# Realms of Calder - 3D Story Adventure Game

A Unity-based third-person adventure game where you play as Calder, a villager destined to awaken with one of four "Realm Aspects" - Ember (fire), Tides (water), Zephyr (air), or Stone (earth).

## Game Overview

**High Concept:** Choose your realm, venture into that world, and complete a quest that tests your values and powers. The story continues across realms in later chapters, but v1 ships with one chosen realm path fully playable from start to finish.

## Controls

### Keyboard & Mouse
- **Move:** WASD
- **Look:** Mouse
- **Jump:** Space
- **Sprint:** Left Shift
- **Interact/Talk:** E
- **Ability:** Q
- **Pause:** Esc

### Gamepad (Xbox)
- **Move:** Left Stick
- **Look:** Right Stick
- **Jump:** A
- **Sprint:** Left Bumper
- **Interact/Talk:** X
- **Ability:** Y
- **Pause:** Start

## Realm Abilities

- **Ember:** Flame Dash - Short forward dash that ignites braziers and clears brambles
- **Tides:** Water Glide - Surf across rivers briefly, extinguish fires
- **Zephyr:** Updraft Leap - Hold jump near vents to gain height, glide for 2s
- **Stone:** Tremor Stomp - Shock small boulders into place, reveal hidden bridges

## Project Structure

```
Assets/
  Game/
    Scripts/
      Core/           # GameManager, SaveSystem, SceneLoader, Input
      Player/         # PlayerController, PlayerAbilityBase, AbilityEmberDash
      Interaction/    # Interactable, NPC, Portal, Switch, Brazier
      Quests/         # Quest, QuestStep, QuestManager
      Dialog/         # DialogSystem, DialogUI
      UI/             # HUDController, PauseMenu, SettingsMenu
      World/          # MovingPlatform, TimedPlatform, Bramble
      Utilities/      # EventBus, Extensions, JsonUtil
    Art/
      Materials/      # URP materials and shaders
      VFX_Placeholders/ # Simple VFX for abilities
      Fonts/          # UI fonts
    Audio/
      Music/          # Ambient and background music
      SFX/            # Sound effects
    Data/
      dialog_village.json
      dialog_ember.json
      quests.json
      npcs.json
      items.json
      settings_default.json
    Scenes/
      MainMenu.unity
      VillageHub.unity
      Realm_Ember.unity
      Realm_Tides.unity
      Realm_Zephyr.unity
      Realm_Stone.unity
      Credits.unity
```

## How to Add Content

### Adding New Dialog
1. Edit the JSON files in `Assets/Game/Data/`
2. Add new dialog nodes with choices and conditions
3. Reference realm-specific conditions using `chosenRealm == "Ember"`

### Adding New Quests
1. Add quest definition to `quests.json`
2. Create quest steps with triggers
3. Use EventBus to trigger quest progression

### Adding New Realms
1. Create new scene (e.g., `Realm_New.unity`)
2. Implement new ability inheriting from `PlayerAbilityBase`
3. Add realm-specific dialog and quests
4. Update portal system to handle new realm

## Build Instructions

1. Open Unity 2022 LTS or newer
2. Open the project folder
3. Go to File > Build Settings
4. Select target platform (Windows/macOS)
5. Click Build

## Development Notes

- Uses Unity URP (Universal Render Pipeline)
- Input System for cross-platform input
- JSON-driven content for easy modding
- Event-driven architecture for decoupled systems
- Autosave system for progress persistence

## Version 1.0 Features

- ✅ Complete VillageHub with realm choice
- ✅ Fully playable Ember realm with questline
- ✅ Stubbed Tides, Zephyr, and Stone realms
- ✅ Save/Load system
- ✅ Dialog system with choices
- ✅ Quest tracking
- ✅ Realm abilities (Ember Dash implemented)
- ✅ Third-person controller and camera
- ✅ UI system (HUD, pause, settings)
- ✅ Audio system (placeholder SFX and music) 