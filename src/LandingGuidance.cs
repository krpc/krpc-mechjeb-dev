using System;
using KRPC.Service.Attributes;
using KRPC.SpaceCenter.ExtensionMethods;
using KRPC.Utils;
using Tuple3 = System.Tuple<double, double, double>;

namespace KRPC.MechJeb
{
    /// <summary>
    /// The Landing Guidance window, which lands at a target or wherever the vessel comes down.
    /// </summary>
    [KRPCClass (Service = "MechJeb")]
    public sealed class LandingGuidance : AutopilotModule
    {
        static Field<object, double> touchdownSpeed;
        static Field<object, bool> deployGears;
        static Field<object, int> limitGearsStage;
        static Field<object, bool> deployChutes;
        static Field<object, int> limitChutesStage;
        static Field<object, bool> rcsAdjustment;
        static Field<object, bool> autowarp;
        static Field<object, bool> jettisonBeforeEntry;
        static Field<object, bool> customEntryPeriapsis;
        static Field<object, double> entryPeriapsis;
        static Field<object, bool> entryPrograde;
        static Field<object, double> entryAoA;
        static Func<object, double> entryAngle;
        static Field<object, bool> keepDescending;
        static Func<object, bool> keepDescendingAvailable;
        static Field<object, bool> hoverslamBraking;
        static Func<object, bool> hoverslamBrakingAvailable;
        static Field<object, bool> limiterMinThrottle;
        static Field<object, double> minThrottle;
        static Action<object, object> landAtPositionTarget;
        static Action<object> stopLanding;
        static Action<object, object> landAtKsc;
        static Action<object, object> landSomewhere;
        static Func<object, int> phase;
        static Func<object, string> detail;
        static Action<object, global::CelestialBody, double, double> setPositionTarget;
        static Func<object, string> getPositionTargetString;
        static Func<object, Vector3d> getPositionTargetPosition;
        static Func<object, double> targetSlope;
        static Action<object> pickPositionTargetOnMap;

        internal static new void Load ()
        {
            var type = Bindings.Type ("MuMech.MechJebModuleLandingAutopilot");
            touchdownSpeed = Bindings.EditableDouble (type, "TouchdownSpeed");
            deployGears = type.Field<object, bool> ("DeployGears");
            limitGearsStage = Bindings.EditableInt (type, "LimitGearsStage");
            deployChutes = type.Field<object, bool> ("DeployChutes");
            limitChutesStage = Bindings.EditableInt (type, "LimitChutesStage");
            rcsAdjustment = type.Field<object, bool> ("RCSAdjustment");
            autowarp = type.Field<object, bool> ("Autowarp");
            jettisonBeforeEntry = type.Field<object, bool> ("JettisonBeforeEntry");
            customEntryPeriapsis = type.Field<object, bool> ("CustomEntryPeriapsis");
            entryPeriapsis = Bindings.EditableDouble (type, "EntryPeriapsis");
            entryPrograde = type.Field<object, bool> ("EntryPrograde");
            entryAoA = Bindings.EditableDouble (type, "EntryAoA");
            entryAngle = type.Method<Func<object, double>> ("EntryAngle");
            keepDescending = type.Field<object, bool> ("KeepDescending");
            keepDescendingAvailable = type.Getter<object, bool> ("KeepDescendingAvailable");
            hoverslamBraking = type.Field<object, bool> ("HoverslamBraking");
            hoverslamBrakingAvailable = type.Getter<object, bool> ("HoverslamBrakingAvailable");
            limiterMinThrottle = type.Field<object, bool> ("LimiterMinThrottle");
            minThrottle = Bindings.EditableDouble (type, "MinThrottle");
            landAtPositionTarget = type.Method<Action<object, object>> ("LandAtPositionTarget");
            stopLanding = type.Method<Action<object>> ("StopLanding");
            landAtKsc = type.Method<Action<object, object>> ("LandAtKsc");
            landSomewhere = type.Method<Action<object, object>> ("LandSomewhere");
            phase = type.Getter<object, int> ("Phase");
            detail = type.Getter<object, string> ("Detail");
            var target = Bindings.Type ("MuMech.MechJebModuleTargetController");
            setPositionTarget = target.Method<Action<object, global::CelestialBody, double, double>> ("SetPositionTarget");
            getPositionTargetString = target.Method<Func<object, string>> ("GetPositionTargetString");
            getPositionTargetPosition = target.Method<Func<object, Vector3d>> ("GetPositionTargetPosition");
            targetSlope = target.Getter<object, double> ("TargetSlope");
            pickPositionTargetOnMap = target.Method<Action<object>> ("PickPositionTargetOnMap");
        }

        internal LandingGuidance () : base ("MechJebModuleLandingAutopilot")
        {
        }

        /// <summary>
        /// The speed at touchdown, in <unit>m/s</unit>.
        /// </summary>
        [KRPCProperty]
        public double TouchdownSpeed {
            get { return touchdownSpeed.Get (Instance); }
            set { touchdownSpeed.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the autopilot deploys the landing gear.
        /// </summary>
        [KRPCProperty]
        public bool DeployGears {
            get { return deployGears.Get (Instance); }
            set { deployGears.Set (Instance, value); }
        }

        /// <summary>
        /// The last stage in which the autopilot deploys the landing gear.
        /// </summary>
        [KRPCProperty]
        public int LimitGearsStage {
            get { return limitGearsStage.Get (Instance); }
            set { limitGearsStage.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the autopilot deploys the parachutes.
        /// </summary>
        [KRPCProperty]
        public bool DeployChutes {
            get { return deployChutes.Get (Instance); }
            set { deployChutes.Set (Instance, value); }
        }

        /// <summary>
        /// The last stage in which the autopilot deploys the parachutes.
        /// </summary>
        [KRPCProperty]
        public int LimitChutesStage {
            get { return limitChutesStage.Get (Instance); }
            set { limitChutesStage.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the autopilot corrects its course with RCS.
        /// </summary>
        [KRPCProperty]
        public bool RCSAdjustment {
            get { return rcsAdjustment.Get (Instance); }
            set { rcsAdjustment.Set (Instance, value); }
        }

        /// <summary>
        /// Set the landing target to a position on the surface of a body.
        /// </summary>
        /// <param name="body">The body.</param>
        /// <param name="latitude">The latitude, in degrees.</param>
        /// <param name="longitude">The longitude, in degrees.</param>
        [KRPCMethod]
        public void SetTarget (SpaceCenter.Services.CelestialBody body, double latitude, double longitude)
        {
            if (ReferenceEquals (body, null))
                throw new ArgumentNullException (nameof (body));
            setPositionTarget (TargetModule, body.InternalBody, latitude, longitude);
        }

        /// <summary>
        /// The landing target as text.
        /// </summary>
        [KRPCMethod]
        public string GetTargetString ()
        {
            return getPositionTargetString (TargetModule);
        }

        /// <summary>
        /// The world space position of the landing target. Throws an exception if there is no
        /// landing target.
        /// </summary>
        [KRPCMethod]
        public Tuple3 GetTargetPosition ()
        {
            CheckTarget ();
            return getPositionTargetPosition (TargetModule).ToTuple ();
        }

        /// <summary>
        /// The steepest slope of the ground at the landing target, in degrees. Throws an
        /// exception if there is no landing target.
        /// </summary>
        [KRPCMethod]
        public double GetTargetSlope ()
        {
            CheckTarget ();
            return targetSlope (TargetModule);
        }

        /// <summary>
        /// Let the player pick the landing target on the map.
        /// </summary>
        [KRPCMethod]
        public void PickTargetOnMap ()
        {
            pickPositionTargetOnMap (TargetModule);
        }

        static object TargetModule {
            get { return MechJeb.TargetController.Instance; }
        }

        /// <summary>
        /// Whether to warp time during the landing, and the burns it makes.
        /// </summary>
        [KRPCProperty]
        public bool Autowarp {
            get { return autowarp.Get (Instance); }
            set { autowarp.Set (Instance, value); }
        }

        /// <summary>
        /// Whether to drop the current stage just above the atmosphere, and aim for the parts
        /// that land, such as a capsule without its service stage.
        /// </summary>
        [KRPCProperty]
        public bool JettisonBeforeEntry {
            get { return jettisonBeforeEntry.Get (Instance); }
            set { jettisonBeforeEntry.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the deorbit burn aims for <see cref="EntryPeriapsis"/>. Otherwise it aims for
        /// a periapsis 10% of the body's radius below the surface, for a steep entry.
        /// </summary>
        /// <remarks>Applies to a body with an atmosphere.</remarks>
        [KRPCProperty]
        public bool CustomEntryPeriapsis {
            get { return customEntryPeriapsis.Get (Instance); }
            set { customEntryPeriapsis.Set (Instance, value); }
        }

        /// <summary>
        /// The altitude of the periapsis that the deorbit burn aims for, in meters. A negative
        /// value is below the surface.
        /// </summary>
        /// <remarks>Requires <see cref="CustomEntryPeriapsis"/>.</remarks>
        [KRPCProperty]
        public double EntryPeriapsis {
            get { return entryPeriapsis.Get (Instance); }
            set { entryPeriapsis.Set (Instance, value); }
        }

        /// <summary>
        /// Whether to fly through the atmosphere nose first, as a spaceplane does. Otherwise the
        /// vessel enters heat shield first, as a capsule does.
        /// </summary>
        [KRPCProperty]
        public bool EntryNoseFirst {
            get { return entryPrograde.Get (Instance); }
            set { entryPrograde.Set (Instance, value); }
        }

        /// <summary>
        /// The angle of attack through the atmosphere, nose up, in degrees.
        /// </summary>
        /// <remarks>
        /// MechJeb keeps one for each value of <see cref="EntryNoseFirst"/>, and this is the one
        /// for its current value. The defaults are 0 heat shield first and 40 nose first. The
        /// landing holds it within 90 degrees.
        /// </remarks>
        [KRPCProperty]
        public double EntryAngleOfAttack {
            get { return entryAoA.Get (Instance); }
            set { entryAoA.Set (Instance, value); }
        }

        /// <summary>
        /// The flight path angle at the top of the atmosphere, relative to the surface, in
        /// degrees. It is negative going down.
        /// </summary>
        /// <remarks>
        /// Above the atmosphere it is the angle after a deorbit burn made now, or on the
        /// current orbit once it reaches the atmosphere. NaN without an atmosphere, inside it,
        /// or when the orbit misses it.
        /// </remarks>
        [KRPCProperty]
        public double EntryAngle {
            get { return entryAngle (Instance); }
        }

        /// <summary>
        /// Whether to keep descending through the end of the braking burn, rather than stop to
        /// hover above the landing site and then descend.
        /// </summary>
        /// <remarks>Applies on a body without an atmosphere. See <see cref="KeepDescendingAvailable"/>.</remarks>
        [KRPCProperty]
        public bool KeepDescending {
            get { return keepDescending.Get (Instance); }
            set { keepDescending.Set (Instance, value); }
        }

        /// <summary>
        /// Whether <see cref="KeepDescending"/> applies on the body the vessel is at, which has
        /// no atmosphere.
        /// </summary>
        [KRPCProperty]
        public bool KeepDescendingAvailable {
            get { return keepDescendingAvailable (Instance); }
        }

        /// <summary>
        /// Whether the hoverslam autopilot flies the braking: one burn as late as it can start,
        /// then its vertical descent. MechJeb's window calls it the "Hoverslam" braking, and
        /// the other the "Classic" one.
        /// </summary>
        /// <remarks>
        /// Applies where <see cref="HoverslamBrakingAvailable"/>. The settings of
        /// <see cref="MechJeb.HoverslamAutopilot"/> then apply to the braking, in place of
        /// <see cref="TouchdownSpeed"/>, <see cref="Autowarp"/> and
        /// <see cref="KeepDescending"/>.
        /// </remarks>
        [KRPCProperty]
        public bool HoverslamBraking {
            get { return hoverslamBraking.Get (Instance); }
            set { hoverslamBraking.Set (Instance, value); }
        }

        /// <summary>
        /// Whether <see cref="HoverslamBraking"/> applies: the body the vessel is at has no
        /// atmosphere, and the hoverslam autopilot is not locked.
        /// </summary>
        [KRPCProperty]
        public bool HoverslamBrakingAvailable {
            get { return hoverslamBrakingAvailable (Instance); }
        }

        /// <summary>
        /// Whether to keep the throttle above <see cref="MinThrottle"/> during the landing.
        /// </summary>
        /// <remarks>
        /// The landing's own setting. The other throttle limits are those of
        /// <see cref="Utilities.Thrust"/>.
        /// </remarks>
        [KRPCProperty]
        public bool LimiterMinThrottle {
            get { return limiterMinThrottle.Get (Instance); }
            set { limiterMinThrottle.Set (Instance, value); }
        }

        /// <summary>
        /// The smallest throttle during the landing, between 0 and 1.
        /// </summary>
        /// <remarks>Requires <see cref="LimiterMinThrottle"/>.</remarks>
        [KRPCProperty]
        public double MinThrottle {
            get { return minThrottle.Get (Instance); }
            set { minThrottle.Set (Instance, value); }
        }

        /// <summary>
        /// Land at the target. See <see cref="SetTarget"/>.
        /// Throws an exception if there is no target, or the vessel is landed or splashed down.
        /// </summary>
        [KRPCMethod]
        public void LandAtTarget ()
        {
            CheckTarget ();
            CheckNotLanded ();
            landAtPositionTarget (Instance, this);
        }

        /// <summary>
        /// Land wherever the vessel comes down, in place of any landing in progress. Throws an
        /// exception if the vessel is landed or splashed down.
        /// </summary>
        [KRPCMethod]
        public void LandSomewhere ()
        {
            CheckNotLanded ();
            landSomewhere (Instance, this);
        }

        /// <summary>
        /// Set the target to the launch pad of the Kerbal Space Center, on the body the vessel
        /// is at, and land there. Throws an exception if the vessel is landed or splashed down,
        /// or the body has no such landing site.
        /// </summary>
        [KRPCMethod]
        public void LandAtKsc ()
        {
            CheckNotLanded ();
            landAtKsc (Instance, this);
            if (!ModuleEnabled)
                throw new InvalidOperationException (
                    "There is no KSC landing site on " + FlightGlobals.ActiveVessel.mainBody.bodyName);
        }

        /// <summary>
        /// The phase of the landing.
        /// </summary>
        [KRPCProperty]
        public LandingPhase Phase {
            get { return (LandingPhase)phase (Instance); }
        }

        /// <summary>
        /// What the landing does now, with its numbers, as MechJeb's window shows it under
        /// <see cref="LandingPhase"/>. It is the status where there is nothing more to say.
        /// </summary>
        [KRPCProperty]
        public string Detail {
            get { return detail (Instance) ?? string.Empty; }
        }

        static void CheckTarget ()
        {
            var targetController = MechJeb.TargetController;
            targetController.Update ();
            if (!targetController.PositionTargetExists)
                throw new InvalidOperationException ("There is no landing target");
        }

        static void CheckNotLanded ()
        {
            if (FlightGlobals.ActiveVessel.LandedOrSplashed)
                throw new InvalidOperationException ("The vessel is landed");
        }

        /// <summary>
        /// Stop the landing.
        /// </summary>
        [KRPCMethod]
        public void AbortAutoland ()
        {
            stopLanding (Instance);
        }
    }

    /// <summary>
    /// The phase of a landing. See <see cref="LandingGuidance.Phase"/>.
    /// </summary>
    [KRPCEnum (Service = "MechJeb")]
    public enum LandingPhase
    {
        /// <summary>
        /// The autopilot is not landing.
        /// </summary>
        None,

        /// <summary>
        /// The deorbit burn.
        /// </summary>
        Deorbit,

        /// <summary>
        /// The coast to the braking burn, with its course corrections.
        /// </summary>
        Coast,

        /// <summary>
        /// The braking burn.
        /// </summary>
        Brake,

        /// <summary>
        /// The final descent to touchdown.
        /// </summary>
        Descend
    }
}
