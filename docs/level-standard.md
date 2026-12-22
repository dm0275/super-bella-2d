# Super Bella level standard

**Sunbell Falls is the minimum quality bar for every level.** A course is ready when its automated checks pass and a playtest shows that each quality area below meets or exceeds the pilot. Keep unfinished work marked as a draft. A strong score in one area cannot compensate for a missed jump cue or an unsafe respawn.

Use [Sunbell Falls](benchmark.md) for the measured runs, [the art guide](art.md) for the palette and [the high route](high-route.jpg), [glide](glide.jpg) and [finish](clear.jpg) for visual comparisons. New themes, mechanics, lengths, difficulty curves, enemy mixes and coin totals can vary. The 28-second limit and 115-coin minimum belong to the pilot.

## Register and test a course

1. Follow the [layout instructions](benchmark.md#tuning-a-second-course). Pair `Assets/Levels/<Name>.json` with `Assets/Scenes/<Name>.unity` under `SuperBella`. Set **Pilot → Course** to that layout, choose a unique, stable save ID and enable the scene in the Unity build scene list.
2. Add an entry to [LevelRoutes.cs](../SuperBella/Assets/Tests/LevelRoutes.cs). Record jump takeoff positions, unusual hold durations and glide zones. Choose a time limit and coin minimum from a successful all-star run. Explain the intended pace and which pickups are optional in the level review.
3. Close the project in the Unity Editor and run `make check` from the repository root. It runs the fixed-step pilot checks, checks layout coverage, and drives each registered scene with a virtual Xbox controller. The route must pass every flag, earn all three Sun Stars, meet its time and coin targets, finish with no retries, show results and replay cleanly.
4. Play the new scene and compare it with the pilot. The Mac build target still packages Sunbell Falls only. Use Play Mode for another scene until it is included in a player build.

The shared menu, disconnect, movement and victory edge cases run in Sunbell Falls. Per-level runs use real controller bindings with simulated inputs. Logs and the NUnit report are in `SuperBella/Logs/` as `benchmark.log`, `playmode.log` and `playmode.xml`.

## Playtest before sign-off

| Area | What to look for |
| --- | --- |
| Teaching and challenge | Introduce a new action in a safe space, let the player practice, then combine it with a hazard. Watch a first attempt without coaching. Note confusing prompts and repeat deaths by checkpoint. |
| Routes and rewards | Coins show takeoff and landing. A player can reach the gate while missing optional stars. A riskier route rewards exploration. Verify optional pickups outside the scripted route are reachable. |
| Movement and recovery | Bella keeps her familiar jump, glide, punch and stomp timing. Fall after each flag. Check safe footing, full hearts, retained pickups and cleared enemies. Restart clears the run and preserves the best time. |
| Camera and controls | See hazards in time at full speed. Keep Bella and the next landing in frame during long jumps. Check keyboard and Xbox prompts, pause, resume, unplug, reconnect, replay and return to title. |
| Sound and feedback | Landings, hits, pickups, checkpoints and stars have distinct responses. Music and effects stay audible without masking one another. Toggle mute and check that the preference survives replay. |
| Finish | Test with a surviving enemy and with missed stars. The clock and combat stop at the gate. Bella lands, the gold wave clears enemies without awarding defeats, and the 1.2× zoom keeps her wink visible. Verify confetti, victory music, animated totals, earned star chimes, record banner and camera reset. |

### Visual comparison

Compare matching moments at the same resolution, ideally the pilot's 1440 × 810. Rate each axis separately. **4/5 matches the approved pilot**, 5 exceeds it, and 1–3 needs another pass. Record evidence for each score.

| Axis | A passing comparison |
| --- | --- |
| Palette | Bella's red cape and gold collectibles stand out in the busiest area. |
| Style | Shapes, lighting and texture detail fit the world. Terrain seams never suggest a false gap. |
| Depth | Foreground, play surfaces and distant layers separate clearly in motion. |
| Silhouette | Bella's pose, enemy tells and platform edges read at gameplay scale. |
| UI | Prompts and counters are legible against the scene and leave the landing clear. |
| Feedback | A player can tell what was collected, hit or activated while moving at full speed. |

## Level review template

Copy this block into the level's review notes in `docs/levels/<Name>.md`. Link captures or clips and leave unverified items pending.

```md
# <Name> — Draft / Ready

- Save ID, scene and build tested
- New challenge, safe introduction and optional route
- Route targets and why they fit
- make check result, time, coins / total, stars, flags, defeats and retries
- Keyboard and Xbox results, including whether hardware or simulated
- First attempt, confusing cues, repeated falls and checkpoint recovery
- Audio, finish with missed stars, finish with all stars and replay
- Palette / style / depth / silhouette / UI / feedback scores with evidence
- Opening, hardest jump, busiest encounter and results captures
- Open issues, fixes and retest outcome
```
