Level Selection

Players can now choose from three unique environments before starting the game: Moon, Desert, and Jungle. Level switching is handled by the LevelButtonsManager script, which manages the level selection buttons in the main menu.


Tank Color Customization

Players can personalize tanks by selecting a custom color in the main menu. This feature required modifications to the StartMenuSlot and GameUIHandler scripts to support color state management and UI synchronization.


UI Button Sound Effects

All buttons in the game now play a click sound on press. The AudioManager script handles both background music playback and button click sounds via a single persistent Singleton. The ButtonSoundSetup script automatically registers the click sound handler on every button in the scene, including after scene reloads.


Bomb Mechanic

The Bomb script (based on ShellExplosion) handles the explosion logic, dealing area damage to nearby tanks. The BombSpawner script manages bomb activation: only one bomb is active at a time, and after it explodes, the next bomb spawns at a different location after a certain delay.
