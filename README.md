# Platormer32

Jogo de plataforma aonde todos os sprites são controles Win32

## Meta

- [x] Movimento básico
- [x] Chão
- [x] Colisão básica com o Chão
- [x] Suporte pra Debugging
- [ ] Tela Inicial (Só aparece no Release por que eu tecnicamente matemáticamente iria perder segundos toda a vez que eu testasse a build no meio do desenvolvimento, então ela fica travada pra só aparecer em builds DEBUG)
- [ ] Gravidade
- [ ] Sprites de verdade
- [ ] Música XMOD/ByteBeat
- [ ] SFX
- [ ] Tradução pra English :united-state:

## Movimentação

Pro jogo ficar completo, ele vai ter que ter pelo menos metade das coisas aqui listadas:


Core Ground Movement

1. Standard Walk/Run: Basic horizontal movement with responsive acceleration and deceleration.
2. Momentum Sprint: Speed gradually builds up over time while moving uninterrupted in one direction.
3. Crouch / Duck: Lowers the player's hitbox to pass under low obstacles.
4. Crouch Walk: Slow, low-profile movement while crouched.
5. Slide: Converts running momentum into a low-hitbox burst of speed across flat ground.
6. Slope Slide: Accelerates the player indefinitely while sliding down angled terrain.
7. Slide Jump: Jumping out of a slide to preserve horizontal momentum and gain extra distance.
8. Skid / Turnaround: A sharp braking animation when reversing direction at high speed.
9. Roll / Tuck: Pressing crouch right before hitting the ground to cancel fall stun and maintain speed.
10. Crawl / Prone: Lying flat to squeeze through tight vents or gaps.
11. Walk-off Ledge Drop: Stepping off a platform without jumping to drop straight down quickly.

Jumping & Air Control

12. Variable Height Jump: Holding the jump button jumps higher; tapping it performs a short hop.
13. Coyote Time: A brief grace window allowing a jump just after walking off a ledge.
14. Jump Buffering: Registering a jump input slightly before touching the ground so the player jumps on the exact landing frame.
15. Double Jump: A standard mid-air jump to gain height or correct trajectory.
16. Triple Jump: Consecutive timed jumps on the ground where each jump goes progressively higher.
17. Long Jump: A low-arc, high-horizontal-speed jump triggered from a crouch or slide.
18. Backflip / Somersault: A high-vertical, low-horizontal jump triggered by reversing direction while jumping.
19. Air Strafe: Fine-tuning horizontal direction while airborne.
20. Apex Hang Time: Slightly reducing gravity at the very peak of a jump for better platforming precision.
21. Fast Fall: Holding down in mid-air to increase gravity and drop faster.
22. Ground Pound / Dive: Slamming straight down from the air to break fragile floors or bounce on landing.
23. Air Stall / Hover: Temporarily freezing vertical fall speed for a split second.
24. Glide: Slowing descent using a cape, parachute, or wind currents.
25. Air Roll / Flip: Cosmetic or hitbox-shrinking mid-air spin that builds style or flow.

Wall Interactions

26. Wall Slide: Slowing descent by pressing against a vertical wall in mid-air.
27. Wall Jump: Kicking off a wall to gain vertical height and horizontal distance away from it.
28. Neutral Wall Jump: Jumping off a wall without holding a direction, allowing the player to climb a single wall.
29. Wall Run (Vertical): Running straight up a wall for a short distance using upward momentum.
30. Wall Run (Horizontal / Background): Running across a background wall in 2.5D/layered 2D spaces.
31. Wall Cling / Stick: Grabbing onto a wall surface indefinitely without sliding down.
32. Wall Climb: Scaling up and down a climbable surface like vines, grates, or rough brick.
33. Wall Vault / Kick-up: Running into a low wall and automatically kicking off it to gain instant elevation.
34. Corner Boost: Clipping the very top edge of a wall during a jump to convert vertical speed into a forward burst.

Ledges, Vaults & Obstacles

35. Ledge Grab: Automatically catching the edge of a platform when jumping near it.
36. Ledge Pull-up: Climbing smoothly from a ledge hang onto the platform above.
37. Ledge Drop: Letting go of a ledge to fall straight down.
38. Ledge Jump: Jumping directly upward or backward from a hanging position.
39. Speed Vault: Automatically vaulting over waist-high obstacles without losing running speed.
40. Kong Vault: Diving hands-first over a wide obstacle and kicking legs through.
41. Lazy Vault: A stylish one-handed sideways vault over low railings.
42. Underbar / Slide-through: Diving feet-first through a narrow gap between two horizontal bars.
43. Step-up / Auto-step: Seamlessly stepping up tiny ankle-high ledges without interrupting running flow.
44. Ledge Shimmy: Moving horizontally while hanging from a ledge.

Bars, Poles & Ropes

45. Horizontal Bar Swing: Grabbing a bar in mid-air and swinging in a 360-degree arc to launch forward.
46. Monkey Bars: Hand-over-hand traversal across ceiling rungs.
47. Vertical Pole Slide: Sliding rapidly down a fireman-style pole.
48. Vertical Pole Climb: Shimmying up a vertical pipe or pole.
49. Pole Vault: Planting a pole or staff into the ground to launch over high walls.
50. Rope Swing: Grabbing a hanging rope, building pendulum momentum, and releasing to launch.
51. Rope Climb: Ascending or descending a hanging rope or chain.
52. Zipline Slide: Hanging onto an angled cable and sliding down with gravity.
53. Zipline Jump: Detaching from a zipline mid-ride with preserved forward momentum.
54. Tightrope / Rail Grind: Balancing or sliding across thin wires, pipes, or rails.

Dashes & Bursts

55. Air Dash (Horizontal): A quick, gravity-defying horizontal burst in mid-air.
56. 8-Way Omni-Dash: Dashing in any of the eight cardinal or diagonal directions.
57. Ground Dash / Dodge: A rapid horizontal burst along the floor.
58. Wave Dash: Dashing diagonally downward into the ground and immediately jumping to retain massive speed.
59. Hyper Dash: Jumping during a horizontal ground dash for a low, fast trajectory.
60. Super Dash: Jumping during a dash to gain extra vertical height alongside horizontal speed.
61. Dash Cancel: Interrupting an animation or recovery state with a dash.
62. Blink / Short Teleport: Instantly warping a short distance forward, passing through thin walls or hazards.
63. Shoulder Bash / Charge: Breaking through fragile walls or doors while maintaining momentum.

Grapples, Hooks & Tethers

64. Grappling Hook (Pendulum): Shooting a tether to a ceiling anchor to swing across wide chasms.
65. Grapple Reel-in: Pulling the player directly toward the anchor point at high speed.
66. Slingshot Grapple: Launching past the anchor point by releasing the grapple at peak tension.
67. Bungee / Elastic Tether: Bouncing off the end of a stretchy tether to gain extra height.
68. Whip / Bar Latch: Hooking onto small rings or pegs mid-air to reset fall momentum.

Environmental & Object Interactions

69. Spring / Bounce Pad: Launching high into the air upon contact with a bouncy surface.
70. Directional Booster: Passing through a ring or pad that shoots the player at a fixed angle.
71. Trampoline / Canopy Bounce: Bouncing higher if the player holds jump on impact.
72. Water Skim / Skip: Running or dashing across the surface of water if moving above a certain speed threshold.
73. Swim / Dive: Free 360-degree movement when submerged in water.
74. Water Breach Jump: Launching out of water like a dolphin when swimming upward at full speed.
75. Ice / Low-Friction Slide: Momentum-heavy movement with delayed stopping on slick surfaces.
76. Conveyor / Treadmill Momentum: Adding or subtracting surface speed to the player's base velocity.
77. Wind Tunnel / Updraft: Floating upward or drifting sideways inside air currents.
78. Crumbling Platform Boost: Jumping off a falling block just as it breaks to gain extra height.
79. Moving Platform Inheritance: Retaining the velocity of a moving platform when jumping off it.
80. Push / Pull Block: Moving heavy crates to create makeshift steps.
81. Door Kick / Bash: Kicking closed doors open while running without breaking stride.
82. Glass Smash / Dive: Diving through breakable windows while airborne.

Momentum, Flow & Advanced Tech

83. Bunny Hop (B-Hop): Jumping on the exact frame of landing repeatedly to bypass ground friction and stack speed.
84. Momentum Transfer: Converting downward fall velocity into forward horizontal speed upon landing on a slope.
85. Flow State / Speed Aura: Entering a boosted movement state after chaining multiple parkour moves cleanly.
86. Wall-Kick Chain: Jumping rapidly back and forth between two close parallel walls.
87. Ledge Cancel: Dropping off the edge of a platform to instantly cancel landing or dash recovery animations.
88. Pogo Bounce: Striking downward with a weapon or feet onto spikes/objects to bounce upward.
89. Hitstop / Impact Frame: A tiny, dramatic pause on heavy landings or wall impacts to sell weight and speed.
90. Safety Roll / Breakfall: Pressing a button right before hitting the ground from lethal heights to survive unharmed.

Gadgets, Abilities & Creative Mechanics

91. Jetpack / Thruster Burst: Holding jump in mid-air to expend fuel for upward thrust.
92. Rocket / Grenade Jump: Using self-inflicted knockback from explosives to launch across the map.
93. Gravity Flip: Inverting personal gravity to run and jump on ceilings.
94. Wall Phase: Temporarily becoming intangible to pass straight through solid obstacles.
95. Time Slow / Bullet Time: Slowing down the game world to line up precise mid-air inputs.
96. Rewind / Ghost Recall: Snapping back to a previous position while keeping or resetting momentum.
97. Ice / Platform Creation: Spawning a temporary solid block beneath the player's feet in mid-air.
98. Magnet Boots: Sticking to metal walls and ceilings regardless of gravity.
99. Shrink / Size Shift: Becoming tiny to fit through cracks and jump higher relative to body size.
100. Shadow / Decoy Swap: Throwing a marker forward and teleporting to its location.
101. Paraglider / Wingsuit: Deploying wings mid-fall to trade vertical drop for extreme horizontal speed.