# SWE402 Game Feel Submission

## Student
Name and student ID: **[FILL IN: your name and student ID]**

## Run
Unity version: developed and tested in Unity **6000.3.27f1** (the same Unity 6.3 LTS line as the course's 6000.3.2f1).

- Scenes: `Assets/_Project/Scenes/Before.unity` (original, unchanged) and `Assets/_Project/Scenes/After.unity` (feedback added).
- Optional extra: `Assets/_Project/Scenes/Extras.unity` is After plus a game-over screen with restart and a guard that ignores the mouse when it is off screen. It is **not** part of the assessed Before/After comparison; `Before` and `After` keep the starter's gameplay rules unchanged.
- Open the project in Unity Hub, open a scene, set the Game view to 16:9 and press Play. Focus the Game view.
- Controls: move the paddle with the mouse, **A/D**, or the **left/right arrows**. The ball launches automatically. See [START-HERE.md](START-HERE.md).
- Setup note: the starter's `Packages/manifest.json` listed three module packages that do not exist in Unity 6.3 (`physicscore2d`, `tetgen`, `timelinefoundation`). They were removed so the project opens cleanly.

## Intended feel
**Playful and punchy.** Hits should feel snappy and rewarding: bricks burst into coloured debris, the paddle and ball squash on contact, sounds rise in pitch with a combo, and the score pops. Everything is short (under about 0.6 s) so the game stays readable and the gameplay is never delayed.

Gameplay is unchanged: level layout, ball speed, paddle controls, colliders, points and lives are exactly as in the starter. No gameplay scripts were edited. All feedback is in new scripts under `Assets/_Project/Scripts/Feedback/`, added to one object, `GameFeelRig`, in `After.unity`. Each script only subscribes to `GameEvents` (in `OnEnable`, unsubscribed in `OnDisable`).

## Improvements
| Improvement | Trigger | Implementation file/object | Purpose |
|---|---|---|---|
| Brick impact | `GameEvents.BrickDestroyed` | `BrickImpactFeedback.cs` on `GameFeelRig` (one reused ParticleSystem + 8 pooled "ghost" flashes) | Makes brick destruction feel like a physical break. Debris is tinted with the brick's colour and finishes in under 0.6 s. Combined with the brick sound (see audio) for the two-technique requirement. |
| Reactive animation | `BallHitPaddle` (paddle + ball), `BallHitWall` (ball) | `ReactiveSquashFeedback.cs` on `GameFeelRig`; animates only the `Visual` child of Paddle and Ball | Paddle squashes, stretches and recoils; the ball squashes along the surface it hit. Computed from a curve each frame, so it always returns to exact original scale. Colliders and physics are untouched. |
| Event-based audio | `BallHitPaddle`, `BrickDestroyed`, `BallLost` | `EventAudioFeedback.cs` on `GameFeelRig`; clips in `Assets/_Project/Resources/Feedback/` (`paddle.wav`, `brick.wav`, `loss.wav`) | Distinct sound per event. Brick pitch rises with the combo count. Per-sound volumes are balanced, and a 0.03 s minimum gap stops rapid hits stacking. Has a `Mute` checkbox for the muted check. |
| Interface feedback | `GameEvents.ScoreChanged` | `ScorePopFeedback.cs` on `GameFeelRig`, text `ScoreText` | The score text pops in size and flashes yellow when points are added, then returns to normal. It takes over text writing via `HUD.ScoreHandledExternally`, always shows the current score, and on disable restores ownership and calls `RefreshScore()`. |
| Additional technique | Continuous (ball movement); cleared on `BallLost` | `BallTrailFeedback.cs` on `GameFeelRig` (TrailRenderer on the ball) | A short tapering trail shows ball speed and direction. It is cleared on relaunch so it never streaks across the screen. |

Supporting cue for the muted check: `LifeLossFeedback.cs` (on `GameFeelRig`) flashes the `LIVES` text red and punches its size on `BallLost`, so ball loss is clearly visible with audio muted. Brick destruction is visible through the debris and flash alone.

No camera shake is used, so there is no shake setting to disable.

## Playtest and revision
Observation, change, and result:

**[FILL IN after a real playtest: have one other person play Before and then After. Do not name them.]**

- Observation(s): [what they said or did]
- Change I made because of it: [e.g. which parameter on `GameFeelRig` you changed, and from what to what]
- Result after the change: [what improved]

## Demonstration video
Link: **[FILL IN: link to your 2-3 minute narrated video with game audio]**

## AI use
Tools, contributions, and how the output was tested and revised:

- **Claude (Anthropic)** was used to plan the approach, write the new C# feedback scripts in `Assets/_Project/Scripts/Feedback/`, synthesize the three sound effects (generated procedurally with Python, so they are original and have no licensing issues), wire the components into `After.unity`, fix the package-manifest errors, and draft this README.
- No JuiceLab feedback modules or other finished solutions were copied. The starter's gameplay scripts were not modified.
- I ran the game in Unity, checked the Console for errors, and tested repeated paddle hits, brick hits and a ball loss. **[FILL IN: add anything you personally tested or tuned, and confirm you reviewed the scripts and can explain them.]**

## Credits
Starter adapted from [JuiceLab](https://github.com/serkoceyhan/JuiceLab) by Serkan Ceyhan, MIT. See LICENSE and SOURCE.md.

Sound effects: synthesized with Python/NumPy for this project (no third-party audio). All other feedback code was written for this assignment (see AI use).
