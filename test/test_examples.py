"""The Python examples of the docs, run against the game as a reader runs them."""

import math
import os
import subprocess
import sys
import threading
import unittest

from krpctools.game.ksp import TestCase

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SCRIPTS = os.path.join(ROOT, "doc", "src", "scripts")


class ExampleTestCase(TestCase):
    mods = ["MechJeb"]
    craft = ""

    @classmethod
    def setUpClass(cls):
        cls.vessel = cls.launch(cls.craft)
        cls.conn = cls.connect()
        cls.wait_until(lambda: cls.conn.mech_jeb.ready)

    def run_example(self, path, timeout, monitor=None):
        """Run an example, with a monitor on its own thread from just before it starts
        until it ends."""
        env = dict(
            os.environ, PYTHONPATH=os.path.join(ROOT, "build", "stubs", "python")
        )
        if monitor is not None:
            monitor.start()
        try:
            result = subprocess.run(
                [sys.executable, os.path.join(SCRIPTS, path)],
                check=False,
                env=env,
                timeout=timeout,
                capture_output=True,
                text=True,
            )
        finally:
            trace = monitor.stop() if monitor is not None else ""
        self.assertEqual(0, result.returncode, result.stdout + result.stderr + trace)
        return result.stdout


class Monitor:
    """Watches the game while an example runs, and time warps where the example has
    none. A subclass acts in act, and undoes it in finish."""

    # Samples per second of wall clock time
    RATE = 5

    def __init__(self, test):
        self.conn = test.connect(use_cached=False)
        self.lines = []
        self._stop = threading.Event()
        self._thread = threading.Thread(target=self._run, daemon=True)
        self._error = None

    def start(self):
        self._thread.start()

    def stop(self):
        """Stop the monitor, and return what it logged, for a failure message."""
        self._stop.set()
        self._thread.join()
        try:
            self.finish()
        finally:
            self.conn.close()
        if self._error is not None:
            raise self._error
        return "\nMonitor:\n" + "\n".join(self.lines) if self.lines else ""

    def log(self, line):
        self.lines.append(line)

    def _run(self):
        try:
            while not self._stop.is_set():
                self.act()
                self._stop.wait(1 / self.RATE)
        except BaseException as error:  # noqa: BLE001
            self._error = error

    def act(self):
        raise NotImplementedError

    def finish(self):
        pass


class LaunchToMinmusMonitor(Monitor):
    """Physics warps through the powered ascent once the aerodynamic forces are small,
    and logs the orbit on each change of body, warp or encounter, as the coasts and
    warps to Minmus are where the tutorial has gone wrong."""

    # The altitude above which the ascent warps, in meters, where the aerodynamic forces
    # are small enough for MechJeb to steer under warp
    WARP_ALTITUDE = 10_000

    # The physics warp factor, 3x. MechJeb's own coast to the edge of the atmosphere
    # warps at 2x.
    WARP = 2

    # The apoapsis up to which the ascent warps, in meters, short of the tutorial's
    # 100 km, so MechJeb cuts the engines at full speed
    WARP_APOAPSIS = 90_000

    def __init__(self, test):
        super().__init__(test)
        self.sc = self.conn.space_center
        self.ascent = self.conn.mech_jeb.ascent_guidance
        self._warping = False
        self._last = None

    def act(self):
        vessel = self.sc.active_vessel
        if vessel is None:
            return
        self._warp_ascent(vessel)
        self._log_orbit(vessel)

    def _warp_ascent(self, vessel):
        warp = (
            self.ascent.enabled
            # "Gravity turn", but not "Fine tuning apoapsis" or MechJeb's own coast
            and self.ascent.status.startswith("Gravity turn")
            and vessel.flight().mean_altitude > self.WARP_ALTITUDE
            and vessel.orbit.apoapsis_altitude < self.WARP_APOAPSIS
        )
        if warp and self.sc.physics_warp_factor != self.WARP:
            self.sc.physics_warp_factor = self.WARP
            self._warping = True
        elif not warp and self._warping:
            self.sc.physics_warp_factor = 0
            self._warping = False

    def _log_orbit(self, vessel):
        orbit = vessel.orbit
        soi = orbit.time_to_soi_change
        next_orbit = orbit.next_orbit
        state = (
            orbit.body.name,
            next_orbit.body.name if next_orbit is not None else None,
            self.sc.rails_warp_factor,
            self.sc.physics_warp_factor,
        )
        if state != self._last:
            self._last = state
            self.log(
                "UT %.0f: %s, Pe %.0f km, Ap %.0f km, next %s in %s s, "
                "warp rails %d physics %d"
                % (
                    self.sc.ut,
                    state[0],
                    orbit.periapsis_altitude / 1000,
                    orbit.apoapsis_altitude / 1000,
                    state[1],
                    "%.0f" % soi if not math.isnan(soi) else "-",
                    state[2],
                    state[3],
                )
            )

    def finish(self):
        if self._warping:
            self.sc.physics_warp_factor = 0


class TestMechJebExample(ExampleTestCase):
    craft = "Kerbal X"

    def test_example(self):
        output = self.run_example("api/mechjeb/MechJebExample.py", timeout=900)
        self.assertIn("Launch complete", output)
        orbit = self.conn.space_center.active_vessel.orbit
        self.assertGreater(orbit.periapsis_altitude, 70000)


class TestLaunchToMinmus(ExampleTestCase):
    craft = "PT Series Munsplorer"

    def test_tutorial(self):
        self.run_example(
            "tutorials/mechjeb/LaunchToMinmus.py",
            timeout=3600,
            monitor=LaunchToMinmusMonitor(self),
        )
        vessel = self.conn.space_center.active_vessel
        self.assertEqual("Minmus", vessel.orbit.body.name)
        self.assertEqual(
            self.conn.space_center.VesselSituation.landed, vessel.situation
        )


if __name__ == "__main__":
    unittest.main()
