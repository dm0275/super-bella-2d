# Super Bella 2D

![Super Bella in Sunbell Falls](docs/title.jpg)

Ratty has caged Bella’s mom and most of the world’s cats. He missed Bella. Read [the Super Bella Story Bible](docs/story-bible.md) for her origin, the cast and proposed story scenes.

Explore Bella’s six proposed worlds in the [World Design Document](docs/world-design.md), trace her route to Ratty’s Volcano on the [concept map](docs/world-map-v3.png) or [compare the six worlds at gameplay height](docs/world-scenes-v2.png).

Run through **Sunbell Falls** to the smiling stone cat gate. Follow the paw coins to learn the jumps, take the high routes for three Sun Stars, or race your best time. Every red flag restores your hearts and sets a checkpoint. A fall or losing all three hearts takes you back to the last flag. Your pickups and defeated bugs stay cleared until you restart.

## Play

Run `make` or `make help` from the repository root to list the available targets without building or launching the game.

On macOS, install the Unity CLI and Unity **6000.6.4f1**. Close the project in the Unity Editor, then run this from the repository root.

```sh
make run
```

This checks the course, builds the Mac app, signs it locally, verifies the signature and launches the game. Use `make build` to skip launching. Unity writes the build log to `SuperBella/Logs/build-mac.log`.

To play in the Editor, open the `SuperBella` project, load [SunbellFalls.unity](SuperBella/Assets/Scenes/SunbellFalls.unity), and press Play. The Scene view uses gizmos to show the course. The game assembles the artwork in Play mode. The standalone app lives at `SuperBella/Builds/Super Bella.app`. Builds are excluded from Git.

### Xbox controls

Connect the controller before launching or during play. Press **A** on the title screen to begin. The gold outline shows the current menu selection. Move with the left stick or D-pad, then press **A** to select. Press up from Play, Resume or Replay to select the speaker.

| Action | Xbox | Keyboard |
| --- | --- | --- |
| Play, select, resume, replay | A | Enter or Space |
| Run | Left stick or D-pad | A / D or arrows |
| Jump | A | Space |
| Glide | Hold A while descending | Hold Space while descending |
| Punch | X | X |
| Pause or resume | Menu | Esc |
| Restart the level | Y | R |
| Return to title from pause or results | B | T |
| Toggle audio | LB | M |

If the active controller disconnects during play, the game pauses. Reconnect it and press **A** to resume, or press **Enter** to continue with the keyboard. Recognized PlayStation and Switch Pro layouts use the same physical button positions and show their own button names. Generic gamepads use Xbox prompts.

Tap jump for a low hop. Land on a bug to bounce or punch as you approach. A scarab takes two hits, but a single hit stuns it long enough to run past. **Run onto a flower to launch, then hold jump to glide.** Release jump to drop onto the next landing.

![Bella takes the high route](docs/high-route.jpg)

## Build and compare

**Every level must meet the [Sunbell Falls quality standard](docs/level-standard.md).** Run `make check` with the Unity project closed to verify the pilot and test every registered level without building or launching the Mac app. The standard includes a playtest checklist and a reusable review template.

The **Super Bella** Editor menu includes **Verify Sunbell Falls** and **Build Mac pilot**. The latter runs the checks before building. With the editor closed, the equivalent Unity CLI commands from the repository root are

```sh
unity test "$PWD/SuperBella" --mode PlayMode --output /tmp/super-bella-tests.xml
unity run "$PWD/SuperBella" -- -nographics -executeMethod SuperBella.CourseChecks.Verify
unity run "$PWD/SuperBella" -- -executeMethod SuperBella.PilotBuild.Mac
```

The [controller tests](SuperBella/Assets/Tests/ControllerTests.cs) drive the scene with simulated input, including a complete Xbox run. The [level benchmark](docs/benchmark.md) covers the reference route, how to adapt the level, and what to measure. See [art and audio](docs/art.md) for the visual style, source assets, font credit, and generation prompts.

The local Mac build uses an ad hoc signature for testing. To refresh and verify that signature after rebuilding with Unity, run the following from the repository root.

```sh
codesign --force --deep --sign - "SuperBella/Builds/Super Bella.app"
codesign --verify --deep --strict "SuperBella/Builds/Super Bella.app"
```
