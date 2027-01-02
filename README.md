# Platformer32

Jogo de plataforma aonde todos os sprites são controles do Windows.

## Meta

- [x] Movimento básico
- [x] Chão
- [x] Colisão básica com o Chão
- [x] Suporte pra Debugging
- [x] Tela Inicial (Só aparece no Release por que eu tecnicamente matemáticamente iria perder segundos toda a vez que eu testasse a build no meio do desenvolvimento, então ela fica travada pra só aparecer em builds DEBUG)
- [x] Gravidade
- [x] Mecanica de Dash
- [ ] Mecanica de Dash no Vidro (passthough)
- [ ] Mecanica de Plank (tabulas no chao que voce quebra quando pula + dá dash + segura pra baixo pra dar um pound)
- [ ] Música XMOD/ByteBeat/MIDI
- [ ] SFX
- [x] Tradução pra English :united-state:
- [x] Add coeams that unlock new areas (WIP)
- [ ] Paid skins so i can earn money (joke iykyk)
- [ ] Gambling so i can earn more money (RNG with in game coins and some card-related minigames)
- [x] Car selling services so i can became even richer muahahahahahah

## Movimentação

Pro jogo ficar completo, ele vai ter que ter pelo menos metade das coisas aqui listadas.

Core Ground Movement

1. Standard Walk/Run: Basic horizontal movement with responsive acceleration and deceleration.
2. Momentum Sprint: Speed gradually builds up over time while moving uninterrupted in one direction.
3. Crouch / Duck: Lowers the player's hitbox to pass under low obstacles.
4. Crouch Walk: Slow, low-profile movement while crouched.
5. Slide: Converts running momentum into a low-hitbox burst of speed across flat ground.
6. Slide Jump: Jumping out of a slide to preserve horizontal momentum and gain extra distance.
7. Skid / Turnaround: A sharp braking animation when reversing direction at high speed.
8. Crawl / Prone: Lying flat to squeeze through tight vents or gaps.
9. Walk-off Ledge Drop: Stepping off a platform without jumping to drop straight down quickly.

Jumping & Air Control

10. Variable Height Jump: Holding the jump button jumps higher; tapping it performs a short hop.
11. Coyote Time: A brief grace window allowing a jump just after walking off a ledge.
12. Jump Buffering: Registering a jump input slightly before touching the ground so the player jumps on the exact landing frame.
13. Double Jump: A standard mid-air jump to gain height or correct trajectory.
14. Triple Jump: Consecutive timed jumps on the ground where each jump goes progressively higher.
15. Long Jump: A low-arc, high-horizontal-speed jump triggered from a crouch or slide.
16. Air Strafe: Fine-tuning horizontal direction while airborne.
17. Apex Hang Time: Slightly reducing gravity at the very peak of a jump for better platforming precision.
18. Fast Fall: Holding down in mid-air to increase gravity and drop faster.
19. Ground Pound / Dive: Slamming straight down from the air to break fragile floors or bounce on landing.
20. Air Stall / Hover: Temporarily freezing vertical fall speed for a split second.

Wall Interactions

21. Wall Slide: Slowing descent by pressing against a vertical wall in mid-air.
22. Wall Jump: Kicking off a wall to gain vertical height and horizontal distance away from it.
23. Neutral Wall Jump: Jumping off a wall without holding a direction, allowing the player to climb a single wall.
24. Wall Run (Vertical): Running straight up a wall for a short distance using upward momentum.
25. Corner Boost: Clipping the very top edge of a wall during a jump to convert vertical speed into a forward burst.

Obstacles

26. Step-up / Auto-step: Seamlessly stepping up tiny ankle-high ledges without interrupting running flow.

Dashes & Bursts

27. Air Dash (Horizontal): A quick, gravity-defying horizontal burst in mid-air.
28. 8-Way Omni-Dash: Dashing in any of the eight cardinal or diagonal directions.
29. Ground Dash / Dodge: A rapid horizontal burst along the floor.
30. Wave Dash: Dashing diagonally downward into the ground and immediately jumping to retain massive speed.
31. Hyper Dash: Jumping during a horizontal ground dash for a low, fast trajectory.
32. Super Dash: Jumping during a dash to gain extra vertical height alongside horizontal speed.
33. Dash Cancel: Interrupting an animation or recovery state with a dash.
34. Blink / Short Teleport: Instantly warping a short distance forward, passing through thin walls or hazards.

Environmental & Object Interactions

35. Spring / Bounce Pad: Launching high into the air upon contact with a bouncy surface.
36. Directional Booster: Passing through a ring or pad that shoots the player at a fixed angle.
37. Trampoline / Canopy Bounce: Bouncing higher if the player holds jump on impact.
38. Water Skim / Skip: Running or dashing across the surface of water if moving above a certain speed threshold.
39. Ice / Low-Friction Slide: Momentum-heavy movement with delayed stopping on slick surfaces.
40. Conveyor / Treadmill Momentum: Adding or subtracting surface speed to the player's base velocity.
41. Wind Tunnel / Updraft: Floating upward or drifting sideways inside air currents.
42. Crumbling Platform Boost: Jumping off a falling block just as it breaks to gain extra height.
43. Moving Platform Inheritance: Retaining the velocity of a moving platform when jumping off it.
44. Glass Smash / Dive: Diving through breakable windows while airborne.

Momentum, Flow & Advanced Tech

45. Bunny Hop (B-Hop): Jumping on the exact frame of landing repeatedly to bypass ground friction and stack speed.
46. Flow State / Speed Aura: Entering a boosted movement state after chaining multiple parkour moves cleanly.
47. Wall-Kick Chain: Jumping rapidly back and forth between two close parallel walls.
48. Ledge Cancel: Dropping off the edge of a platform to instantly cancel landing or dash recovery animations.
49. Hitstop / Impact Frame: A tiny, dramatic pause on heavy landings or wall impacts to sell weight and speed.

Gadgets, Abilities & Creative Mechanics

50. Rocket / Grenade Jump: Using self-inflicted knockback from explosives to launch across the map.
51. Wall Phase: Temporarily becoming intangible to pass straight through solid obstacles.
52. Time Slow / Bullet Time: Slowing down the game world to line up precise mid-air inputs.
53. Rewind / Ghost Recall: Snapping back to a previous position while keeping or resetting momentum.
54. Ice / Platform Creation: Spawning a temporary solid block beneath the player's feet in mid-air.
55. Shrink / Size Shift: Becoming tiny to fit through cracks and jump higher relative to body size.
56. Shadow / Decoy Swap: Throwing a marker forward and teleporting to its location.

# AI Disclosure / Usagem de IA
Partes do código foram feitas com ajuda de IA: o opencode ajudou a
generalizar o código das fases e em ajustes de gameplay, e o Muse
fez correções via pull request, o Level 5 e o sistema de save. O level
design das outras fases, os ghosts dos fundos e as piadas nos botões são
meus. O ImgBot otimizou as imagens dos ghosts.
