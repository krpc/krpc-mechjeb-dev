Changes relative to the MechJeb service of the kRPC release each version is built against.
The changes kRPC's service made before then are in kRPC's own changelog.

## [v1.1.0]

Built against kRPC v0.9.0, for MechJeb dev-2.16.0.0-2251.

- **Breaking:** Build against kRPC 0.9.0, which the service now needs
- Add the base class `ComputerModule` for the modules a client can enable and disable, and the
  base classes `Operation` and `TimedOperation` for the maneuver planner's operations, as in
  kRPC's MechJeb service. `HoverslamAutopilot` derives from `ComputerModule` too
- Add stubs for kRPC 0.9's Go and Rust clients, and their API reference
- Write the API example and the Minmus tutorial in every client language, as kRPC's docs do
- `OperationTransfer` with `Capture` off meets the target again, as MechJeb dev-2.16.0.0-2123
  fixes. `MatchOrbit` and `LagTime` are ignored without `Capture`
- Autostaging keeps a drop tank with a built-in separation motor until the tank is empty, as in
  MechJeb dev-2.16.0.0-2121. It dropped such boosters once the launch clamps released
- PSG's automatic `DragCoefficient` and `ReferenceArea` leave out the parts that stay on the
  pad, such as a launch tower, as in MechJeb dev-2.16.0.0-2128
- Add `ManeuverPlanner.BurnDuration`, MechJeb's estimate of the time to burn a change in
  velocity, and of the time into the burn at which half of it is made
- `HoverslamAutopilot`'s prediction runs only while the autopilot is enabled or the new
  `ShowPrediction` is on, as in MechJeb dev-2.16.0.0-2166. `HasPrediction` was false otherwise
- `Operation.MakeNodes` makes a burn that falls after the orbit's change of sphere of
  influence on the orbit after it, with a notice in `ErrorMessage`, as MechJeb's window does
  since dev-2.16.0.0-2188. It also checks the nodes as the window does, and an error other than
  an `OperationException` now gives MechJeb's message in an `OperationException`
- `PSGSettings.SpinupLeadTime` is the end of a guided coast in which the vessel turns and spins
  up, and the spin is held through the unguided burns after it, as in MechJeb dev-2.16.0.0-2206
- `PSGSettings.GuidanceStatus` is `ENABLED`, `INITIALIZED` and then `BURNING` before liftoff,
  and `BURNING` through the vertical ascent, pitchover and gravity turn, as in MechJeb
  dev-2.16.0.0-2189. The PSG ascent holds the launch until it has a solution
- `AscentGuidance.ArgumentOfPeriapsisFlag` works with any launch, timed or not, as in MechJeb
  dev-2.16.0.0-2246
- The PSG ascent plans a pitchover and a gravity turn, and flies them without solving again until
  guidance takes over, as in MechJeb dev-2.16.0.0-2228. It leaves the roll free in the vertical
  ascent, so `AscentSettings.VerticalRoll` and `RollAltitude` apply to the classic ascent only,
  and no longer plans for the ascent's dynamic pressure limit
- A launch to the plane or LAN of a target follows the target's orbit as it precesses during the
  countdown, as with Principia, since MechJeb dev-2.16.0.0-2245
- `Translatron` keeps the fraction of a speed when its mode changes, as in MechJeb
  dev-2.16.0.0-2235
- The classic ascent's circularization and the rendezvous autopilot turn
  `ManeuverPlanner.RCSOnly` off, as in MechJeb dev-2.16.0.0-2139
- **Breaking:** Remove `PSGSettings.PitchRate`, as PSG plans its own pitchover since MechJeb
  dev-2.16.0.0-2228 and ignores it
- **Breaking:** Remove `MJServiceException`, as kRPC's MechJeb service does. An invalid mode
  now throws `ArgumentException`, an attitude reference that `AttitudeReference` lacks throws
  `InvalidOperationException`, and a module, operation or attitude controller missing from the
  installed MechJeb throws the same error as any other missing member. `Operation.MakeNodes`
  lets an unexpected error from MechJeb through
- Add `StageStats`, the delta-v, burn time, thrust and mass of each stage from MechJeb's fuel
  flow simulation, as in kRPC's MechJeb service
- MechJeb's changes up to dev-2.16.0.0-2251 that change what the service does:
  - Maneuver planner: changes of periapsis, apoapsis and eccentricity and circularizations make
    the cheapest burn (2161), the transfer finds earlier windows (2162), and the operations plan
    on hyperbolic orbits (2156–2160)
  - The node executor keeps a burn on the engines across a gap between stages (2139)
  - Landing guidance: a new deorbit and entry (2132, 2165, 2194), landing predictions that no
    longer change KSP's lift and drag curves (2132), and a descent on airless bodies that does
    not stop to hover (2193). It gives back the Translatron's kill horizontal speed (2149) and the
    RCS group (2191) as it found them
  - The hoverslam plans with 10 % of its thrust in reserve, and steers in the vertical
    descent (2196)
  - Thrust limiter: the overheat limit looks at the running engines only, an acceleration limit
    below the engines' minimum thrust holds the throttle at 0.01, and preventing jet flameout no
    longer holds back rockets (2147, 2213)
  - With RssMode on, MechJeb no longer overwrites the throttle that kRPC sets (2215)
  - A fairing holds back the other parts of its stage until the fairing conditions are met (2175)
  - The attitude controllers estimate lower torque (2178, 2181), and MechJeb resets the Better
    controller's tuning once (2183)
- Add `LandingGuidance.CustomEntryPeriapsis`, `EntryPeriapsis`, `EntryNoseFirst`,
  `EntryAngleOfAttack` and `EntryAngle`, the entry settings of MechJeb dev-2.16.0.0-2132
- Add `LandingGuidance.KeepDescending` and `KeepDescendingAvailable`, MechJeb dev-2.16.0.0-2193's
  descent without a hover on a body without an atmosphere. It is on by default
- Add `LandingGuidance.HoverslamBraking` and `HoverslamBrakingAvailable`, MechJeb
  dev-2.16.0.0-2196's braking with the hoverslam autopilot on a body without an atmosphere
- Add `LandingGuidance.LandAtKsc`, MechJeb's "Land at KSC". `LandSomewhere` stops a landing in
  progress first, as MechJeb's "Land somewhere" does since dev-2.16.0.0-2171
- Add `LandingGuidance.Phase` and `Detail`, the phase and status line that MechJeb
  dev-2.16.0.0-2195 shows in Landing Guidance
- Add `LandingGuidance.GetTargetSlope`, the slope of the ground at the landing target that
  MechJeb dev-2.16.0.0-2197 shows in Landing Guidance
- Add `HoverslamAutopilot.ThrustReserve`, the thrust that the hoverslam keeps in reserve since
  MechJeb dev-2.16.0.0-2196, 10 % by default
- Add `AscentGuidance.Phase`, `Skips` and `Detail`, the phases and status line that MechJeb
  dev-2.16.0.0-2207 shows in the Ascent window
- Add `PSGSettings.ProgressSteps`, `ProgressStepsDone` and `ProgressStepName`, the progress of
  guidance's first solve that MechJeb dev-2.16.0.0-2207 shows before liftoff
- Add `PSGSettings.ClosedLoopThreshold`, the dynamic pressure at which guidance takes over from
  the gravity turn since MechJeb dev-2.16.0.0-2228, 2500 Pa by default
- Add `Autostaging.Autostage`, the Autostage switch of the Utilities window, which MechJeb
  dev-2.16.0.0-2170 moved to the staging controller
- Add `AttitudeAdjustment.MaxStoppingAngle`, `NoseFirst` and `RollFadeAngle`, settings of the
  Better controller from MechJeb dev-2.16.0.0-2182 and 2183

## [v1.0.0]

Built against kRPC v0.8.0, for MechJeb dev-2.16.0.0-2120.

- Start from the MechJeb service of kRPC v0.8.0
- Bind the maneuver planner, attitude adjustment, solar panel, antenna and vessel state members
  MechJeb 2.16 renamed
- `RCSThrottle` and `LimiterMinThrottle` default to false, as in MechJeb 2.16
- `DeployableController.RetractAll` leaves parts that are still extending extended, as in
  MechJeb 2.16

- Removed in MechJeb 2.16
  - **Breaking:** Remove `AircraftAutopilot` and `AircraftApproach`, as MechJeb 2.16 has no
    aircraft autopilot
  - **Breaking:** Remove `OperationInterplanetaryTransfer`. Use `OperationAdvancedTransfer`

- Ascent
  - **Breaking:** Replace the PVG ascent with PSG, Polynomial SQP Guidance: `AscentType.PVG`
    with `AscentType.PSG`, and `PVGSettings` with `PSGSettings`. PSG plans the stages itself,
    so the PVG stage settings go
  - **Breaking:** Set the PSG target orbit with `AscentGuidance.PeriapsisAltitude`,
    `ApoapsisAltitude`, `BurnoutAltitude`, `FlightPathAngle` and `ArgumentOfPeriapsis`, in place
    of `DesiredApoapsis`, `AttachAltFlag`, `DesiredAttachAlt` and `DesiredFPA`
  - **Breaking:** Move `CorrectiveSteering`, `CorrectiveSteeringGain`, `LimitAngleOfAttack`,
    `MaxAngleOfAttack`, `AngleOfAttackLimitFadeoutPressure` and `SkipCircularization` from
    `AscentSettings` to `ClassicPath`, as they apply to the classic ascent only
  - **Breaking:** `AscentSettings.Staging` and `Thrust` are the ascent's own settings,
    `AscentStaging` and `AscentThrustLimits`, which apply in place of the general ones while
    the ascent flies
  - **Breaking:** `AscentSettings.Autowarp` is the ascent's own, no longer shared with the
    maneuver planner
  - **Breaking:** Rename `AutodeploySolarPanels` to `AutoDeploySolarPanels`
  - **Breaking:** Remove `LaunchToRendezvous`, `LaunchPhaseAngle`, and the `Rendezvous` and
    `Unknown` launch modes, as MechJeb 2.16 times every launch itself
  - **Breaking:** Rename `LaunchToMatchLan` and `AscentLaunchMode.MatchLan` to
    `LaunchToTargetLan` and `TargetLan`
  - Add `AscentGuidance.TimeToLaunch`, and the guidance state of the PSG ascent to
    `PSGSettings`

- Maneuver planner
  - **Breaking:** Replace `OperationTransfer.Rendezvous` with `MatchOrbit`, its opposite, as in
    MechJeb 2.16
  - **Breaking:** `OperationAdvancedTransfer` defaults to MechJeb's porkchop mode. Set `Mode`
    to `LimitedTime` for the search up to `MaxArrivalTime`
  - Add the porkchop selection to `OperationAdvancedTransfer`, with `SelectLowestDeltaV`,
    `SelectAsap`, `Select` and the selected departure, duration and delta-v
  - Add `TargetInclination` to `OperationAdvancedTransfer`, and `Inclination` to
    `OperationCourseCorrection` and `OperationMoonReturn`
  - Add `OperationStationaryOrbit`
  - Add `InitialWarpLeadTime`, `AlignedTolerance` and `WarpAlignedTolerance` to the node
    execution settings of `ManeuverPlanner`

- Add `HoverslamAutopilot`, MechJeb 2.16's single-burn landing, with its landing prediction
- **Breaking:** `LandingGuidance.Autowarp` is the landing's own, no longer shared with the
  maneuver planner
- Add `LimiterMinThrottle`, `MinThrottle` and `JettisonBeforeEntry` to `LandingGuidance`
- Add the fairing conditions and `DropSolids` to `Autostaging`
