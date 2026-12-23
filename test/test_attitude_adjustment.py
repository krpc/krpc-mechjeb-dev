import unittest

from mechjeb_test_case import MechJebTestCase


class TestAttitudeAdjustment(MechJebTestCase):
    def test_settings(self):
        adjustment = self.mj.attitude_adjustment
        self.assert_settings(
            [
                (adjustment, "rcs_auto", True),
                (adjustment, "controller", self.mj.AttitudeController.mj),
                (adjustment, "max_stopping_angle", 30),
                (adjustment, "nose_first", False),
                (adjustment, "roll_fade_angle", 60),
            ]
        )

    def test_default_controller(self):
        self.assertEqual(
            self.mj.AttitudeController.better,
            self.mj.attitude_adjustment.controller,
        )

    def test_default_better_settings(self):
        adjustment = self.mj.attitude_adjustment
        self.assertAlmostEqual(13.5, adjustment.max_stopping_angle)
        self.assertTrue(adjustment.nose_first)
        self.assertAlmostEqual(45, adjustment.roll_fade_angle)


if __name__ == "__main__":
    unittest.main()
