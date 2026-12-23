import math
import unittest

from mechjeb_test_case import MechJebTestCase


class TestLandingGuidance(MechJebTestCase):
    def test_settings(self):
        landing = self.mj.landing_guidance
        self.assert_settings(
            [
                (landing, "touchdown_speed", 1.5),
                (landing, "deploy_gears", False),
                (landing, "limit_gears_stage", 2),
                (landing, "deploy_chutes", False),
                (landing, "limit_chutes_stage", 2),
                (landing, "rcs_adjustment", False),
                (landing, "autowarp", False),
                (landing, "jettison_before_entry", True),
                (landing, "custom_entry_periapsis", True),
                (landing, "entry_periapsis", 25000),
                (landing, "entry_nose_first", True),
                (landing, "keep_descending", False),
                (landing, "hoverslam_braking", True),
                (landing, "limiter_min_throttle", True),
                (landing, "min_throttle", 0.25),
            ]
        )

    def test_read_only(self):
        landing = self.mj.landing_guidance
        self.assertEqual("Off", landing.status)
        self.assertEqual(self.mj.LandingPhase.none, landing.phase)
        self.assertEqual("Off", landing.detail)
        # Inside the atmosphere
        self.assertTrue(math.isnan(self.mj.landing_guidance.entry_angle))
        # Kerbin has an atmosphere
        self.assertFalse(self.mj.landing_guidance.keep_descending_available)
        self.assertFalse(self.mj.landing_guidance.hoverslam_braking_available)

    def test_entry_angle_of_attack(self):
        landing = self.mj.landing_guidance
        nose_first = landing.entry_nose_first
        try:
            # One for each entry attitude
            for value in (False, True):
                landing.entry_nose_first = value
                old = landing.entry_angle_of_attack
                landing.entry_angle_of_attack = 12.5
                self.assertAlmostEqual(12.5, landing.entry_angle_of_attack)
                landing.entry_nose_first = not value
                self.assertNotAlmostEqual(12.5, landing.entry_angle_of_attack)
                landing.entry_nose_first = value
                landing.entry_angle_of_attack = old
        finally:
            landing.entry_nose_first = nose_first

    def test_target(self):
        landing = self.mj.landing_guidance
        target = self.mj.target_controller
        landing.set_target(self.sc.bodies["Kerbin"], -0.1, -74.5)
        try:
            self.wait_until(lambda: target.position_target_exists)
            self.assertNotEqual("", landing.get_target_string())
            self.assertEqual(3, len(landing.get_target_position()))
            # The launch pad is flat
            self.assertLess(landing.get_target_slope(), 10)
        finally:
            self.sc.clear_target()
            self.wait_while(lambda: target.position_target_exists)
        for get in (landing.get_target_position, landing.get_target_slope):
            with self.assertRaisesRegex(RuntimeError, "no landing target"):
                get()

    def test_landed(self):
        landing = self.mj.landing_guidance
        target = self.mj.target_controller
        with self.assertRaisesRegex(RuntimeError, "no landing target"):
            landing.land_at_target()
        landing.set_target(self.sc.bodies["Kerbin"], -0.1, -74.5)
        try:
            self.wait_until(lambda: target.position_target_exists)
            with self.assertRaisesRegex(RuntimeError, "landed"):
                landing.land_at_target()
        finally:
            self.sc.clear_target()
        for land in (landing.land_somewhere, landing.land_at_ksc):
            with self.assertRaisesRegex(RuntimeError, "landed"):
                land()
        self.assertFalse(landing.enabled)


if __name__ == "__main__":
    unittest.main()
