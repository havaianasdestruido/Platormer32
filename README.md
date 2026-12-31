# Platformer32

Jogo de plataforma aonde todos os sprites são controles Win32

## Meta

- [x] Movimento básico
- [x] Chão
- [x] Colisão básica com o Chão
- [x] Suporte pra Debugging
- [x] Tela Inicial (Só aparece no Release por que eu tecnicamente matemáticamente iria perder segundos toda a vez que eu testasse a build no meio do desenvolvimento, então ela fica travada pra só aparecer em builds DEBUG)
- [x] Gravidade
- [ ] Sprites de verdade
- [ ] Música XMOD/ByteBeat
- [ ] SFX
- [ ] Tradução pra English :united-state:
- [ ] Add coeams that unlock new areas
- [ ] Paid skins so i can earn money
- [ ] Gambling so i can earn more money
- [x] Car selling services so i can became even richer muahahahahahah

## Movimentação

Pro jogo ficar completo, ele vai ter que ter pelo menos metade das coisas aqui listadas.

> Nota: itens que exigem geometria inclinada, rotação, pêndulos/tethers, movimento 360° ou gravidade invertida foram removidos — todos os sprites são controles Win32 retangulares (AABB, sem rotação) com gravidade vertical fixa.

Core Ground Movement

1. Standard Walk/Run: Basic horizontal movement with responsive acceleration and deceleration.
2. Momentum Sprint: Speed gradually builds up over time while moving uninterrupted in one direction.
3. Crouch / Duck: Lowers the player's hitbox to pass under low obstacles.
4. Crouch Walk: Slow, low-profile movement while crouched.
5. Slide: Converts running momentum into a low-hitbox burst of speed across flat ground.
6. Slide Jump: Jumping out of a slide to preserve horizontal momentum and gain extra distance.
7. Skid / Turnaround: A sharp braking animation when reversing direction at high speed.
8. Roll / Tuck: Pressing crouch right before hitting the ground to cancel fall stun and maintain speed.
9. Crawl / Prone: Lying flat to squeeze through tight vents or gaps.
10. Walk-off Ledge Drop: Stepping off a platform without jumping to drop straight down quickly.

Jumping & Air Control

11. Variable Height Jump: Holding the jump button jumps higher; tapping it performs a short hop.
12. Coyote Time: A brief grace window allowing a jump just after walking off a ledge.
13. Jump Buffering: Registering a jump input slightly before touching the ground so the player jumps on the exact landing frame.
14. Double Jump: A standard mid-air jump to gain height or correct trajectory.
15. Triple Jump: Consecutive timed jumps on the ground where each jump goes progressively higher.
16. Long Jump: A low-arc, high-horizontal-speed jump triggered from a crouch or slide.
17. Backflip / Somersault: A high-vertical, low-horizontal jump triggered by reversing direction while jumping.
18. Air Strafe: Fine-tuning horizontal direction while airborne.
19. Apex Hang Time: Slightly reducing gravity at the very peak of a jump for better platforming precision.
20. Fast Fall: Holding down in mid-air to increase gravity and drop faster.
21. Ground Pound / Dive: Slamming straight down from the air to break fragile floors or bounce on landing.
22. Air Stall / Hover: Temporarily freezing vertical fall speed for a split second.
23. Glide: Slowing descent using a cape, parachute, or wind currents.
24. Air Roll / Flip: Cosmetic or hitbox-shrinking mid-air spin that builds style or flow.

Wall Interactions

25. Wall Slide: Slowing descent by pressing against a vertical wall in mid-air.
26. Wall Jump: Kicking off a wall to gain vertical height and horizontal distance away from it.
27. Neutral Wall Jump: Jumping off a wall without holding a direction, allowing the player to climb a single wall.
28. Wall Run (Vertical): Running straight up a wall for a short distance using upward momentum.
29. Wall Cling / Stick: Grabbing onto a wall surface indefinitely without sliding down.
30. Wall Climb: Scaling up and down a climbable surface like vines, grates, or rough brick.
31. Wall Vault / Kick-up: Running into a low wall and automatically kicking off it to gain instant elevation.
32. Corner Boost: Clipping the very top edge of a wall during a jump to convert vertical speed into a forward burst.

Ledges, Vaults & Obstacles

33. Ledge Grab: Automatically catching the edge of a platform when jumping near it.
34. Ledge Pull-up: Climbing smoothly from a ledge hang onto the platform above.
35. Ledge Drop: Letting go of a ledge to fall straight down.
36. Ledge Jump: Jumping directly upward or backward from a hanging position.
37. Speed Vault: Automatically vaulting over waist-high obstacles without losing running speed.
38. Kong Vault: Diving hands-first over a wide obstacle and kicking legs through.
39. Lazy Vault: A stylish one-handed sideways vault over low railings.
40. Underbar / Slide-through: Diving feet-first through a narrow gap between two horizontal bars.
41. Step-up / Auto-step: Seamlessly stepping up tiny ankle-high ledges without interrupting running flow.
42. Ledge Shimmy: Moving horizontally while hanging from a ledge.

Poles

43. Vertical Pole Slide: Sliding rapidly down a fireman-style pole.
44. Vertical Pole Climb: Shimmying up a vertical pipe or pole.

Dashes & Bursts

45. Air Dash (Horizontal): A quick, gravity-defying horizontal burst in mid-air.
46. 8-Way Omni-Dash: Dashing in any of the eight cardinal or diagonal directions.
47. Ground Dash / Dodge: A rapid horizontal burst along the floor.
48. Wave Dash: Dashing diagonally downward into the ground and immediately jumping to retain massive speed.
49. Hyper Dash: Jumping during a horizontal ground dash for a low, fast trajectory.
50. Super Dash: Jumping during a dash to gain extra vertical height alongside horizontal speed.
51. Dash Cancel: Interrupting an animation or recovery state with a dash.
52. Blink / Short Teleport: Instantly warping a short distance forward, passing through thin walls or hazards.
53. Shoulder Bash / Charge: Breaking through fragile walls or doors while maintaining momentum.

Environmental & Object Interactions

54. Spring / Bounce Pad: Launching high into the air upon contact with a bouncy surface.
55. Directional Booster: Passing through a ring or pad that shoots the player at a fixed angle.
56. Trampoline / Canopy Bounce: Bouncing higher if the player holds jump on impact.
57. Water Skim / Skip: Running or dashing across the surface of water if moving above a certain speed threshold.
58. Ice / Low-Friction Slide: Momentum-heavy movement with delayed stopping on slick surfaces.
59. Conveyor / Treadmill Momentum: Adding or subtracting surface speed to the player's base velocity.
60. Wind Tunnel / Updraft: Floating upward or drifting sideways inside air currents.
61. Crumbling Platform Boost: Jumping off a falling block just as it breaks to gain extra height.
62. Moving Platform Inheritance: Retaining the velocity of a moving platform when jumping off it.
63. Push / Pull Block: Moving heavy crates to create makeshift steps.
64. Door Kick / Bash: Kicking closed doors open while running without breaking stride.
65. Glass Smash / Dive: Diving through breakable windows while airborne.

Momentum, Flow & Advanced Tech

66. Bunny Hop (B-Hop): Jumping on the exact frame of landing repeatedly to bypass ground friction and stack speed.
67. Flow State / Speed Aura: Entering a boosted movement state after chaining multiple parkour moves cleanly.
68. Wall-Kick Chain: Jumping rapidly back and forth between two close parallel walls.
69. Ledge Cancel: Dropping off the edge of a platform to instantly cancel landing or dash recovery animations.
70. Pogo Bounce: Striking downward with a weapon or feet onto spikes/objects to bounce upward.
71. Hitstop / Impact Frame: A tiny, dramatic pause on heavy landings or wall impacts to sell weight and speed.
72. Safety Roll / Breakfall: Pressing a button right before hitting the ground from lethal heights to survive unharmed.

Gadgets, Abilities & Creative Mechanics

73. Jetpack / Thruster Burst: Holding jump in mid-air to expend fuel for upward thrust.
74. Rocket / Grenade Jump: Using self-inflicted knockback from explosives to launch across the map.
75. Wall Phase: Temporarily becoming intangible to pass straight through solid obstacles.
76. Time Slow / Bullet Time: Slowing down the game world to line up precise mid-air inputs.
77. Rewind / Ghost Recall: Snapping back to a previous position while keeping or resetting momentum.
78. Ice / Platform Creation: Spawning a temporary solid block beneath the player's feet in mid-air.
79. Shrink / Size Shift: Becoming tiny to fit through cracks and jump higher relative to body size.
80. Shadow / Decoy Swap: Throwing a marker forward and teleporting to its location.
81. Paraglider / Wingsuit: Deploying wings mid-fall to trade vertical drop for extreme horizontal speed.