using System;
using KRPC.Mods;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb
{
    /// <summary>
    /// The autostaging settings, which the Utilities and Ascent Settings windows show.
    /// </summary>
    [KRPCClass (Service = "MechJeb")]
    public sealed class Autostaging : ComputerModule
    {
        static Field<object, double> autostagePreDelay;
        static Field<object, double> autostagePostDelay;
        static Field<object, int> autostageLimit;
        static Field<object, double> fairingMaxDynamicPressure;
        static Field<object, double> fairingMinAltitude;
        static Field<object, double> clampAutoStageThrustPct;
        static Field<object, double> fairingMaxAerothermalFlux;
        static Field<object, bool> hotStaging;
        static Field<object, double> hotStagingLeadTime;
        static Field<object, bool> fairingMaxDynamicPressureEnabled;
        static Field<object, bool> fairingMinAltitudeEnabled;
        static Field<object, bool> fairingMaxAerothermalFluxEnabled;
        static Field<object, bool> dropSolids;
        static Field<object, double> dropSolidsTwrPct;
        static Field<object, bool> autostage;
        static Field<object, bool> autostagingOnce;
        static Action<object, object> autostageOnce;

        internal static new void Load ()
        {
            var type = Bindings.Type ("MuMech.MechJebModuleStagingController");
            autostagePreDelay = Bindings.EditableDouble (type, "AutostagePreDelay");
            autostagePostDelay = Bindings.EditableDouble (type, "AutostagePostDelay");
            autostageLimit = Bindings.EditableInt (type, "AutostageLimit");
            fairingMaxDynamicPressure = Bindings.EditableDouble (type, "FairingMaxDynamicPressure");
            fairingMinAltitude = Bindings.EditableDouble (type, "FairingMinAltitude");
            clampAutoStageThrustPct = Bindings.EditableDouble (type, "ClampAutoStageThrustPct");
            fairingMaxAerothermalFlux = Bindings.EditableDouble (type, "FairingMaxAerothermalFlux");
            hotStaging = type.Field<object, bool> ("HotStaging");
            hotStagingLeadTime = Bindings.EditableDouble (type, "HotStagingLeadTime");
            fairingMaxDynamicPressureEnabled = type.Field<object, bool> ("FairingMaxDynamicPressureEnabled");
            fairingMinAltitudeEnabled = type.Field<object, bool> ("FairingMinAltitudeEnabled");
            fairingMaxAerothermalFluxEnabled = type.Field<object, bool> ("FairingMaxAerothermalFluxEnabled");
            dropSolids = type.Field<object, bool> ("DropSolids");
            dropSolidsTwrPct = Bindings.EditableDouble (type, "DropSolidsTwrPct");
            autostage = type.Field<object, bool> ("Autostage");
            autostagingOnce = type.Field<object, bool> ("AutostagingOnce");
            autostageOnce = type.Method<Action<object, object>> ("AutostageOnce");
        }

        internal Autostaging () : base ("MechJebModuleStagingController")
        {
        }

        /// <summary>
        /// The Autostage switch of MechJeb's Utilities window, which MechJeb saves with the
        /// vessel.
        /// </summary>
        /// <remarks>
        /// The controller is enabled while the switch is on, or while anything else uses it,
        /// such as the service when <see cref="ComputerModule.Enabled"/> is set, or an autopilot that
        /// autostages.
        /// </remarks>
        [KRPCProperty]
        public bool Autostage {
            get { return autostage.Get (Instance); }
            set { autostage.Set (Instance, value); }
        }

        /// <summary>
        /// The delay before each staging, in seconds.
        /// </summary>
        [KRPCProperty]
        public double AutostagePreDelay {
            get { return autostagePreDelay.Get (Instance); }
            set { autostagePreDelay.Set (Instance, value); }
        }

        /// <summary>
        /// The delay after each staging, in seconds.
        /// </summary>
        [KRPCProperty]
        public double AutostagePostDelay {
            get { return autostagePostDelay.Get (Instance); }
            set { autostagePostDelay.Set (Instance, value); }
        }

        /// <summary>
        /// The last stage the controller activates.
        /// </summary>
        [KRPCProperty]
        public int AutostageLimit {
            get { return autostageLimit.Get (Instance); }
            set { autostageLimit.Set (Instance, value); }
        }

        /// <summary>
        /// Whether to wait for <see cref="FairingMaxDynamicPressure"/> to jettison a fairing.
        /// </summary>
        [KRPCProperty]
        public bool FairingMaxDynamicPressureEnabled {
            get { return fairingMaxDynamicPressureEnabled.Get (Instance); }
            set { fairingMaxDynamicPressureEnabled.Set (Instance, value); }
        }

        /// <summary>
        /// The largest dynamic pressure at which the controller jettisons a fairing, in pascals.
        /// </summary>
        /// <remarks>Requires <see cref="FairingMaxDynamicPressureEnabled"/>.</remarks>
        [KRPCProperty]
        public double FairingMaxDynamicPressure {
            get { return fairingMaxDynamicPressure.Get (Instance); }
            set { fairingMaxDynamicPressure.Set (Instance, value); }
        }

        /// <summary>
        /// Whether to wait for <see cref="FairingMinAltitude"/> to jettison a fairing.
        /// </summary>
        [KRPCProperty]
        public bool FairingMinAltitudeEnabled {
            get { return fairingMinAltitudeEnabled.Get (Instance); }
            set { fairingMinAltitudeEnabled.Set (Instance, value); }
        }

        /// <summary>
        /// The lowest altitude at which the controller jettisons a fairing, in meters.
        /// </summary>
        /// <remarks>Requires <see cref="FairingMinAltitudeEnabled"/>.</remarks>
        [KRPCProperty]
        public double FairingMinAltitude {
            get { return fairingMinAltitude.Get (Instance); }
            set { fairingMinAltitude.Set (Instance, value); }
        }

        /// <summary>
        /// The fraction of full thrust at which the controller releases the launch clamps.
        /// </summary>
        [KRPCProperty]
        public double ClampAutoStageThrustPct {
            get { return clampAutoStageThrustPct.Get (Instance); }
            set { clampAutoStageThrustPct.Set (Instance, value); }
        }

        /// <summary>
        /// Whether to wait for <see cref="FairingMaxAerothermalFlux"/> to jettison a fairing.
        /// </summary>
        [KRPCProperty]
        public bool FairingMaxAerothermalFluxEnabled {
            get { return fairingMaxAerothermalFluxEnabled.Get (Instance); }
            set { fairingMaxAerothermalFluxEnabled.Set (Instance, value); }
        }

        /// <summary>
        /// The largest aerothermal flux at which the controller jettisons a fairing, in
        /// <unit>W/m^2</unit>.
        /// </summary>
        /// <remarks>Requires <see cref="FairingMaxAerothermalFluxEnabled"/>.</remarks>
        [KRPCProperty]
        public double FairingMaxAerothermalFlux {
            get { return fairingMaxAerothermalFlux.Get (Instance); }
            set { fairingMaxAerothermalFlux.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the controller ignites the next stage before the current one burns out.
        /// </summary>
        [KRPCProperty]
        public bool HotStaging {
            get { return hotStaging.Get (Instance); }
            set { hotStaging.Set (Instance, value); }
        }

        /// <summary>
        /// The time before burnout at which a hot staging happens, in seconds.
        /// </summary>
        /// <remarks>Requires <see cref="HotStaging"/>.</remarks>
        [KRPCProperty]
        public double HotStagingLeadTime {
            get { return hotStagingLeadTime.Get (Instance); }
            set { hotStagingLeadTime.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the controller drops the solid boosters of the next stage early, once their
        /// thrust no longer pays for their mass.
        /// </summary>
        [KRPCProperty]
        public bool DropSolids {
            get { return dropSolids.Get (Instance); }
            set { dropSolids.Set (Instance, value); }
        }

        /// <summary>
        /// The fraction of the vessel's thrust-to-weight ratio at which the solid boosters
        /// drop, between 0 and 1.
        /// </summary>
        /// <remarks>Requires <see cref="DropSolids"/>.</remarks>
        [KRPCProperty]
        public double DropSolidsTwrPct {
            get { return dropSolidsTwrPct.Get (Instance); }
            set { dropSolidsTwrPct.Set (Instance, value); }
        }

        /// <summary>
        /// Whether the controller disables itself after the next staging.
        /// </summary>
        /// <remarks>See <see cref="AutostageOnce"/>.</remarks>
        [KRPCProperty]
        public bool AutostagingOnce {
            get { return autostagingOnce.Get (Instance); }
        }

        /// <summary>
        /// Enable the controller until the next staging. Throws an exception if the controller is
        /// enabled.
        /// </summary>
        [KRPCMethod]
        public void AutostageOnce ()
        {
            if (Enabled)
                throw new InvalidOperationException ("Autostaging is enabled");
            autostageOnce (Instance, this);
        }
    }
}
