"""The base classes of the MechJeb tests.

This file is not named test_* so pytest does not collect it. pytest puts this directory on
sys.path, so the test modules import it by its name.
"""

import os
from typing import TYPE_CHECKING, cast

from krpctools.game.ksp import TestCase

if TYPE_CHECKING:
    # This service's stub, from scripts/stubs.py. The connection is typed with the MechJeb
    # service of the kRPC release, which lacks the members this service adds.
    from krpc_mechjeb_dev import MechJeb

CRAFT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "craft")


def mechjeb(conn) -> MechJeb:
    """The connection's MechJeb service, typed with this service's stub."""
    return cast("MechJeb", conn.mech_jeb)


class MechJebTestCase(TestCase):
    """A vessel with MechJeb on the launch pad."""

    mods = ["MechJeb"]
    craft = "Basic"

    @classmethod
    def setUpClass(cls):
        cls.vessel = cls.launch(cls.craft, directory=CRAFT)
        cls.conn = cls.connect()
        cls.mj = mechjeb(cls.conn)
        cls.sc = cls.conn.space_center
        cls.wait_until(lambda: cls.mj.ready)

    def assert_settings(self, settings):
        """Set and restore each setting, given as (object, attribute, value to set)."""
        for obj, name, value in settings:
            with self.subTest(cls=type(obj).__name__, member=name):
                old = getattr(obj, name)
                self.assertNotEqual(value, old)
                setattr(obj, name, value)
                if isinstance(value, float):
                    self.assertAlmostEqual(value, getattr(obj, name), places=4)
                else:
                    self.assertEqual(value, getattr(obj, name))
                setattr(obj, name, old)
                self.assertEqual(old, getattr(obj, name))


class MechJebInOrbitTestCase(MechJebTestCase):
    """A vessel with MechJeb in a 100 km circular orbit of Kerbin, with its engine active."""

    @classmethod
    def setUpClass(cls):
        super().setUpClass()
        cls.set_circular_orbit("Kerbin", 100000)
        cls.wait_until(lambda: cls.mj.ready)
        cls.vessel.control.activate_next_stage()
        cls.planner = cls.mj.maneuver_planner

    def tearDown(self):
        self.vessel.control.remove_nodes()
