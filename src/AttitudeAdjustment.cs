using System;
using KRPC.Service.Attributes;
using KRPC.Utils;

namespace KRPC.MechJeb
{
    /// <summary>
    /// The Attitude Adjustment window, which selects the attitude controller that the
    /// autopilots steer with.
    /// </summary>
    [KRPCClass (Service = "MechJeb")]
    public sealed class AttitudeAdjustment : ComputerModule
    {
        static Field<object, bool> rcsAuto;
        static Field<object, int> activeController;
        static Action<object, int> setActiveController;
        static Func<object, System.Collections.IList> controllers;
        static Type betterControllerType;
        static Action<object> upgradeSettings;
        static Field<object, double> maxStoppingAngle;
        static Field<object, bool> useNosePointing;
        static Field<object, double> rollFadeAngle;

        internal static new void Load ()
        {
            var type = Bindings.Type ("MuMech.MechJebModuleAttitudeController");
            rcsAuto = type.Field<object, bool> ("RCSAuto");
            activeController = type.Field<object, int> ("ActiveController");
            setActiveController = type.Method<Action<object, int>> ("SetActiveController");
            controllers = type.Getter<object, System.Collections.IList> ("_controllers");
            var better = Bindings.Type ("MuMech.AttitudeControllers.BetterController");
            betterControllerType = better.Type;
            upgradeSettings = better.Method<Action<object>> ("UpgradeSettings");
            maxStoppingAngle = Bindings.EditableDouble (better, "MaxStoppingAngle");
            useNosePointing = better.Field<object, bool> ("UseNosePointing");
            rollFadeAngle = Bindings.EditableDouble (better, "RollFadeAngle");
        }

        internal AttitudeAdjustment () : base ("MechJebModuleAttitudeController")
        {
        }

        /// <summary>
        /// Whether the attitude controller turns RCS on for a large attitude error, and off once
        /// the vessel settles.
        /// </summary>
        [KRPCProperty]
        public bool RCSAuto {
            get { return rcsAuto.Get (Instance); }
            set { rcsAuto.Set (Instance, value); }
        }

        /// <summary>
        /// MechJeb's Better controller, with its settings brought up to date, as MechJeb does
        /// before it engages the controller.
        /// </summary>
        object BetterController {
            get {
                foreach (var controller in controllers (Instance)) {
                    if (betterControllerType != null && betterControllerType.IsInstanceOfType (controller)) {
                        upgradeSettings (controller);
                        return controller;
                    }
                }
                throw new MJServiceException ("MechJeb's Better attitude controller not found");
            }
        }

        /// <summary>
        /// The largest angle, in degrees, that a stop at full torque may take from the fastest
        /// turn rate. 0 leaves the rate to the stopping and flip times.
        /// </summary>
        /// <remarks>Applies to the <see cref="AttitudeController.Better"/> controller.</remarks>
        [KRPCProperty]
        public double MaxStoppingAngle {
            get { return maxStoppingAngle.Get (BetterController); }
            set { maxStoppingAngle.Set (BetterController, value); }
        }

        /// <summary>
        /// Whether pitch and yaw follow the shortest turn of the nose, with roll blended in
        /// between <see cref="RollFadeAngle"/> and the roll control range. MechJeb's window
        /// calls it "Nose first, roll blended in".
        /// </summary>
        /// <remarks>Applies to the <see cref="AttitudeController.Better"/> controller.</remarks>
        [KRPCProperty]
        public bool NoseFirst {
            get { return useNosePointing.Get (BetterController); }
            set { useNosePointing.Set (BetterController, value); }
        }

        /// <summary>
        /// The error of the nose's direction, in degrees, above which the controller does not
        /// roll.
        /// </summary>
        /// <remarks>
        /// Applies to the <see cref="AttitudeController.Better"/> controller, with
        /// <see cref="NoseFirst"/>.
        /// </remarks>
        [KRPCProperty]
        public double RollFadeAngle {
            get { return rollFadeAngle.Get (BetterController); }
            set { rollFadeAngle.Set (BetterController, value); }
        }

        /// <summary>
        /// The attitude controller.
        /// </summary>
        [KRPCProperty]
        public AttitudeController Controller {
            get { return (AttitudeController)activeController.Get (Instance); }
            set { setActiveController (Instance, (int)value); }
        }
    }

    /// <summary>
    /// An attitude controller of MechJeb. See <see cref="AttitudeAdjustment.Controller"/>.
    /// </summary>
    [KRPCEnum (Service = "MechJeb")]
    public enum AttitudeController
    {
        /// <summary>
        /// MechJeb's original attitude controller.
        /// </summary>
        MJ,

        /// <summary>
        /// The attitude controller of kOS.
        /// </summary>
        Kos,

        /// <summary>
        /// A hybrid of the MechJeb and kOS controllers.
        /// </summary>
        Hybrid,

        /// <summary>
        /// MechJeb's default controller.
        /// </summary>
        Better,

        /// <summary>
        /// A linear-quadratic regulator.
        /// </summary>
        LQR
    }
}
