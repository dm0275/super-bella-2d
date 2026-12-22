# Sunbell Falls benchmark

The approved gameplay and artwork are preserved in Git commit `68638b4` with Unity `6000.6.4f1`. Use this version to resolve any ambiguity if the current pilot changes. The [level standard](level-standard.md) defines which qualities carry over to new courses.

Bella starts at x = 0 and finishes by landing at the cat gate at x = 252. The clock starts on Play. Pause stops the clock. Death adds recovery time and preserves collected items. Restart clears the run and keeps the personal best on the device. The goal is open regardless of the number of coins and stars collected.

## Reference runs

| Run | Time | Sun Stars | Coins | Defeats | Retries |
| --- | ---: | ---: | ---: | ---: | ---: |
| Fixed-step simulation | 27.38 s | 3 / 3 | 118 / 145 | 7 / 14 | 0 |
| Unity Play Mode with scripted Xbox input | 27.40 s | 3 / 3 | 120 / 145 | 7 / 14 | 0 |
| Mac player with scripted keyboard input | 28.32 s | 3 / 3 | 120 / 145 | 7 / 14 | 0 |

The [editor check](../SuperBella/Assets/Editor/CourseChecks.cs) is the repeatable baseline. It starts immediately and advances at 120 simulation steps per second. Its speed route passes with all flags, three stars, at least 115 coins, zero respawns, and a time below 28 seconds. The [Xbox check](../SuperBella/Assets/Tests/ControllerTests.cs) uses a virtual controller at 60 Hz. It alternates between the D-pad and left stick and presses A and X through the Input System. Separate tests cover menu focus, pause on disconnect, reconnect, movement and the Mac wired and wireless layouts. The separate player check included a short wait at spawn and sampled input at 60 Hz. These runs do not estimate how long a first-time player will take. Each route finishes with all stars. A perfect coin route has yet to be tested.

## Finish sequence

The first grounded step at the gate locks time, coins, stars, retries and defeats. A separate clock drives the 2.5-second celebration. Bella jumps, lands at 0.64 seconds and sends a golden ring through the frozen enemies. Each surviving enemy disappears in sparkles as the wave reaches it. Its health and the defeat count stay unchanged.

The camera zooms to 1.2×, then moves to leave Bella visible beside the results. The coin counter climbs to the saved total and each earned star appears with a chime. The first completion or a faster time earns a new record banner. Replay and Title are available as soon as the card appears.

For a new course, leave room to the right of the gate for the camera pan. Check both a finish with surviving enemies and one with all three stars. Confirm that replay restores the normal camera and movement.

![Bella winks beside the animated results in the Mac player](clear.jpg)

## How the route teaches movement

| Span | Focus | Design check |
| --- | --- | --- |
| 0–64 | Learn to run, punch or stomp, then jump along the coins. | A safe runway precedes the first ladybug. The two raised ledges lead to the first star. Missing them leaves a lower path. |
| 64–151 | Use the cape, then meet a scarab and a flower. | The 9-unit gap needs a running glide. Run onto the flower near 121 for the second star. |
| 151–193 | Combine enemies and elevation changes. | Learn to pass a stunned scarab. The next flag restores health before the last launch. |
| 193–252 | Chain a flower boost, glide and quick landings. | Run onto the flower near 199 before holding jump. Release near 211 and jump again from the narrow ledges. The last scarab guards the gate. |

![The final launch](glide.jpg)

## Tuning a second course

1. Duplicate [the JSON layout](../SuperBella/Assets/Levels/SunbellFalls.json) and [the scene](../SuperBella/Assets/Scenes/SunbellFalls.unity). Give the layout a unique `id` for the save key, set its title and assign it to the scene's **Pilot → Course** field. Keep this pilot as a comparison scene.
2. Lay out terrain in increasing x order. The first and last solid surfaces supply spawn and finish elevations. A surface starts at its left edge `x`, has a walkable top at `y` and extends right by `width`. Set `ledge` to true for a floating, one-way surface. Enable Scene gizmos to see platforms, item centers, patrol bounds and flags.
3. Use the same movement constants for direct comparisons. A full-speed run is 9.4 units/s. A held jump peaks about 2.8 units above takeoff. Releasing near the apex covers about 7 units on flat ground. A sustained glide reaches about 12 units. Standard gaps here are 3–5 units. Leave extra room for takeoff and landing.
4. Define each coin trail by its first point, count, horizontal step, total rise and extra height at the middle of its arc. Place stars, hearts, flags and flowers individually. Keep flags sorted and on safe ground. Use empty arrays for unused categories. For the current HUD, keep three stars and short hint text.
5. Add patrols with a `type` of `ladybug`, `wasp` or `scarab`, two distinct horizontal limits and a foot elevation. Wasps oscillate around that elevation. Test checkpoint approaches from above as well as on foot.
6. Register the new scene and its Xbox route, run `make check`, then complete the [level review](level-standard.md). The Mac menu command intentionally builds only Sunbell Falls.

## Visual review

The captures are from the Mac player at 1440 × 810. The final pass also moved the tree roots farther onto the stone platforms. Scores are qualitative on a five-point scale.

| Axis | First pass | Revised | Evidence |
| --- | ---: | ---: | --- |
| Palette | 4 | 4 | Red cape and gold collectibles separate from the cool valley. |
| Style | 3 | 4 | Overlapping cliff tiles remove false gaps in the runway. |
| Depth | 3 | 4 | Mist tints the middle islands without showing the mountain behind them. |
| Silhouette | 4 | 4 | Glasses and cape remain legible during a jump. |
| UI | 3 | 4 | A dark backing keeps the empty star slots visible against leaves. |
| Feedback | 3 | 4 | Pickup sparks, checkpoint and star callouts, and a clearer flower cue register in motion. |

The Unity setup used the installed Universal 2D template, Cinemachine and the template's uGUI and Input System. The new UI skill targets a later editor, so this pilot uses the installed Canvas APIs. Unity's 3D art and lighting recipes were skipped for the illustrated 2D scene. The music and effects use separate audio sources with one mute preference. No cloud connection, account services or publishing step is required.

Implementation references included the Unity skill guides for new projects, CLI, packages, Pipeline, URP, UI and game craft, plus the local Cinemachine 2D and Position Composer documentation. The setup used the project, terms, visual baseline, package selection, integration, build and play-mode guides. The review used the art, camera, motion, playable loop, effects, audio, shell and visual scorecard references.
