# Super Bella 2D

![Super Bella in Sunbell Falls](docs/title.jpg)

Run through **Sunbell Falls** to the smiling stone cat gate. Follow the paw coins to learn the jumps, take the high routes for three Sun Stars, or race your best time. Every red flag restores your hearts and sets a checkpoint. A fall or losing all three hearts takes you back to the last flag. Your pickups and defeated bugs stay cleared until you restart.

## Play

Open `SuperBella` in Unity **6000.6.4f1**, open [SunbellFalls.unity](SuperBella/Assets/Scenes/SunbellFalls.unity), and press Play. The Scene view uses gizmos to show the course. The game assembles the artwork in Play mode. The Mac build lives at `SuperBella/Builds/Super Bella.app` after a local build. Builds are excluded from Git.

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Start, confirm, resume | Enter or Space | South (A) |
| Run | A / D or arrows | Left stick or D-pad |
| Jump | Space | South (A) |
| Glide | Hold jump while descending | Hold jump while descending |
| Punch | X | West (X) |
| Pause or resume | Esc | Menu |
| Restart | R | North (Y) |
| Return to title while paused or after finishing | T | East (B) |
| Toggle audio | M | Click the speaker on the title or pause screen |

Tap jump for a low hop. Land on a bug to bounce or punch as you approach. A scarab takes two hits, but a single hit stuns it long enough to run past. **Run onto a flower to launch, then hold jump to glide.** Release jump to drop onto the next landing.

![Bella takes the high route](docs/high-route.jpg)

## Build and compare

The **Super Bella** Editor menu includes **Verify Sunbell Falls** and **Build Mac pilot**. The latter runs the checks before building. With the editor closed, the equivalent Unity CLI commands from the repository root are

```sh
unity run "$PWD/SuperBella" -- -nographics -executeMethod SuperBella.CourseChecks.Verify
unity run "$PWD/SuperBella" -- -executeMethod SuperBella.PilotBuild.Mac
```

The [level benchmark](docs/benchmark.md) covers the reference route, how to adapt the level, and what to measure. See [art and audio](docs/art.md) for the visual style, source assets, font credit, and generation prompts.

The local Mac build uses an ad hoc signature for testing. To refresh and verify that signature after rebuilding with Unity, run the following from the repository root.

```sh
codesign --force --deep --sign - "SuperBella/Builds/Super Bella.app"
codesign --verify --deep --strict "SuperBella/Builds/Super Bella.app"
```
