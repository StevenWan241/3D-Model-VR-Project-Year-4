# Animation Project

**Yu Lin Wan**

## Overview

This is an interactive animation demo made with Blender and Unity. My character is a person in a suit carrying a katana. I created the character with a character generator, worked on the rig and animation in Blender, then brought it into Unity to control it in a third person scene.

**Controls**

| Input | Action |
|---|---|
| W A S D | Move |
| Space | Jump |
| Left mouse button | Slash |
| Right mouse button | Defend |
| No input for 10 seconds | Sheathe animation plays |
| R | Turn the character into a ragdoll |
| T | Reset the character |

## 1. Character Creation

My character idea comes from Aki Hayakawa in the anime Chainsaw Man. I used MakeHuman to create the base character and gave it a dark suit, a shirt, a striped tie and red hair.

![Character created in MakeHuman](docs/images/Makehuman_Model.png)

## 2. Character Rigging

I created the bones in Blender myself, one by one, following the video my lecturer provided. I checked that the bones sit inside the model, then did the vertex weighting in Blender.

## 3. Animation Clips

The pose below is from my sheathe animation, where both arms move to handle the katana. I'm showing it as a screenshot for now.

I made the sheathe, slash and defend animations myself in Blender.

| Animation | Moving joints |
|---|---|
| Sheathe | Both arms |
| Slash | Elbows and wrists |
| Defend | Shoulder, elbows, wrists and legs |

![Sheathe animation pose in Blender](docs/images/Animation_in_Blender.png)

## 4. Unity Import and Retargeting

I exported the model as an FBX and set its rig to Humanoid in Unity. I used it with the same default armature setup as the Starter Assets third person controller, so the existing movement animations play on my character. I put the textures in a texture folder and created materials with them assigned as the Base Map.

## 5. Animation State Machine

My Animator Controller has two layers.

**Base Layer** handles the whole body movement:

- Idle Walk Run Blend
- JumpStart
- InAir
- JumpLand
- IdleSheathe

**Upper Body layer** has the slash and defend states. I added this extra layer so I can slash or defend while walking or jumping with smoother transitions. The legs keep doing the movement animation while the upper body does the action. I think this works better than putting everything in one layer, because I would need a lot more states and transitions.

Left click triggers slash and right click triggers defend through `SwordInput.cs`. I made both of these animations myself in Blender. IdleSheathe plays after 10 seconds with no movement or mouse click input.

![Character, armature and state machine in Unity](docs/images/ASM_and_Armature_in_Unity.png)

## 6. Blend Trees

The Idle Walk Run Blend state uses a blend tree to mix idle, walk and run based on speed. It uses the Starter Assets clips.

## 7. Meta Channels

I added an Animation Event near the last few frames of the IdleSheathe animation. When it fires, `SwordHolder.cs` records the position of the katana mesh and attaches it to the hips (pelvis) bone, so the katana stays at the character's side after being sheathed. I used an event so the attach happens at the right moment in the animation.

## 8. Ragdoll

Pressing R turns the character into a ragdoll and pressing T resets it. `RagdollController.cs` handles this.

1. **At the start**, it finds the bone rigidbodies and colliders, saves the position and rotation of each child transform, and keeps the ragdoll switched off.
2. **Pressing R** turns off the Animator, Character Controller, movement script and sword input. Then it turns on the bone physics and colliders. The bones get the character's current speed, so a running character keeps moving as it falls.
3. **Pressing T** turns the ragdoll off, puts the bones back to their saved pose and moves the character to where the hips ended up.

In short, either the animation controls the body or the physics does, and the script switches between them.



https://github.com/user-attachments/assets/d069e6d9-642e-4ac9-82d5-8f5a314f7c17



## 9. Scripting and Interactive Scene

| Script | What it does |
|---|---|
| `RagdollController.cs` | Switches the ragdoll on with R and resets the character with T |
| `SwordHolder.cs` | Records the katana position at the end of IdleSheathe and attaches it to the hips bone |
| `SwordInput.cs` | Plays slash on left click and defend on right click, and plays IdleSheathe after 10 seconds with no movement or click input |

In the scene the player can move around, jump, slash, defend, trigger the ragdoll and reset the character.

## 10. Problems and Fixes

### Ragdoll launching and head stuck in the air

When I pressed R, the character would either fly very high or the head would hang in the air like it was resting on an invisible wall. The head collider was much bigger than the actual head. I made it smaller to fit the model and that fixed both problems. I think the oversized collider was overlapping other colliders, so the physics pushed the body away.

## References

- Aki Hayakawa, Chainsaw Man by Tatsuki Fujimoto (character inspiration)
- Octodemy, "Export 3D Models to Unity: Blender FBX Settings", YouTube. [Watch tutorial](https://www.youtube.com/watch?v=dQWHU8yDpAo). Used for the FBX export settings.
- Brackeys, "RAGDOLL PYHSICS in Unity!", YouTube. [Watch video](https://www.youtube.com/watch?v=DInV-jHm9rk). Used to check my ragdoll toggle approach.
