# MED3\_PI3DW

Individual Game Project for the course: "Programming of Interactive 3D Worlds"

Made in Unity 6000.5.1f1 LTS
To play open the scene: Game\_Plains.unity and press play



### Game Overview:



**Controls:**

* Move with "WASD".
* Dodge/Dash with "left-shift".
* Attack with "Left-MouseButton".
* Orient player character with mouse movement.

**About the Game:**

* Attacks and dodge/dash are done in the oriented direction.
* Movement is slower in the opposite direction from orientation.
* Moving in front of enemies or attacking them will alert them to take chase.
* Dodging/Dashing gives invulnerability shortly and provides quick movement

**Tweaks:**

* Enemy awareness and several other options can be tweaked in the unity inspector.
* Select an enemy in the scene to view gizmos



##### Original Plan:

The original plan was to make a semi Zelda clone with multiple enemies and a small level with a clear end goal. The current game and what will be submitted, is very much a prototype. There is no clear goal or win-condition, only a loss-condition being when you run out of health, although enemies are rather easy to defeat.



### Scripts:

* CameraFollow.cs - Locks the camera to a specific orientation \& angle while following player and adding smoothing.
* FaceCamera.cs - Used to align non-hud UI with the camera (enemy health bars etc.)
* GameOver.cs - Game over screen logic and buttons to quit or restart.
* EnemyBase.cs - Enemy Base class allowing for quick enemy developing.
* MeleeEnemy1.cs - Basic Melee Enemy subclass of EnemyBase (Found in "Scripts/Enemies/MeleeEnemy1.cs").
* Health.cs - Health Class used by both player and enemies.
* HealthBar.cs - Backend HealthBar logic used for Player HUD and enemy health bars.
* PlayerController.cs - Large player controller handling: movement, aiming, attack, dodge/dash and death.
* SwordHitbox.cs - Used by player and enemies to attack using sword, including logic to ensure no friendly fire.0



### Models, Prefabs, Music \& Textures:

* Player and enemy models made using unity primitives (very simple)
* Grass asset originally made by me for Unreal 5 (supposed to have render texture shader)
* Textures and poster skybox are downloaded from https://freestylized.com
* Grass Noise Texture is generated using ChatGPT
* Music used in the video and the game is from Genshin Impact's OST by Hoyo-mix and is allowed free use in personal non-commercial capacity.