using System;
using KRPC.MechJeb.Maneuver;
using KRPC.Service.Attributes;

namespace KRPC.MechJeb
{
    /// <summary>
    /// The Maneuver Planner window, which makes maneuver nodes for its operations, and
    /// executes them.
    /// </summary>
    /// <remarks>
    /// MechJeb shares the operations, and most of their settings, between vessels.
    /// </remarks>
    [KRPCClass (Service = "MechJeb")]
    public sealed class ManeuverPlanner
    {
        static Func<Array> operations;

        readonly OperationAdvancedTransfer operationAdvancedTransfer = new OperationAdvancedTransfer ();
        readonly OperationApoapsis operationApoapsis = new OperationApoapsis ();
        readonly OperationCircularize operationCircularize = new OperationCircularize ();
        readonly OperationCourseCorrection operationCourseCorrection = new OperationCourseCorrection ();
        readonly OperationEccentricity operationEccentricity = new OperationEccentricity ();
        readonly OperationEllipticize operationEllipticize = new OperationEllipticize ();
        readonly OperationInclination operationInclination = new OperationInclination ();
        readonly OperationKillRelVel operationKillRelVel = new OperationKillRelVel ();
        readonly OperationLambert operationLambert = new OperationLambert ();
        readonly OperationLan operationLan = new OperationLan ();
        readonly OperationLongitude operationLongitude = new OperationLongitude ();
        readonly OperationMoonReturn operationMoonReturn = new OperationMoonReturn ();
        readonly OperationPeriapsis operationPeriapsis = new OperationPeriapsis ();
        readonly OperationPlane operationPlane = new OperationPlane ();
        readonly OperationResonantOrbit operationResonantOrbit = new OperationResonantOrbit ();
        readonly OperationSemiMajor operationSemiMajor = new OperationSemiMajor ();
        readonly OperationStationaryOrbit operationStationaryOrbit = new OperationStationaryOrbit ();
        readonly OperationTransfer operationTransfer = new OperationTransfer ();

        internal static void Load ()
        {
            operations = Bindings.Type ("MuMech.MechJebModuleManeuverPlanner").StaticGetter<Array> ("_operation");
        }

        internal ManeuverPlanner ()
        {
        }

        /// <summary>
        /// The MechJeb operation of the given type name, such as <c>OperationApoapsis</c>.
        /// </summary>
        internal static object Operation (string name)
        {
            foreach (var operation in operations ()) {
                if (operation.GetType ().Name == name)
                    return operation;
            }
            throw new MJServiceException ("MechJeb operation " + name + " not found");
        }

        /// <summary>
        /// The operation that transfers to another planet, at the departure that needs the
        /// least delta-v.
        /// </summary>
        [KRPCProperty]
        public OperationAdvancedTransfer OperationAdvancedTransfer {
            get { return operationAdvancedTransfer; }
        }

        /// <summary>
        /// The operation that changes the apoapsis.
        /// </summary>
        [KRPCProperty]
        public OperationApoapsis OperationApoapsis {
            get { return operationApoapsis; }
        }

        /// <summary>
        /// The operation that circularizes the orbit.
        /// </summary>
        [KRPCProperty]
        public OperationCircularize OperationCircularize {
            get { return operationCircularize; }
        }

        /// <summary>
        /// The operation that fine tunes the closest approach to the target.
        /// </summary>
        [KRPCProperty]
        public OperationCourseCorrection OperationCourseCorrection {
            get { return operationCourseCorrection; }
        }

        /// <summary>
        /// The operation that changes the eccentricity.
        /// </summary>
        [KRPCProperty]
        public OperationEccentricity OperationEccentricity {
            get { return operationEccentricity; }
        }

        /// <summary>
        /// The operation that changes both the periapsis and the apoapsis.
        /// </summary>
        [KRPCProperty]
        public OperationEllipticize OperationEllipticize {
            get { return operationEllipticize; }
        }

        /// <summary>
        /// The operation that changes the inclination.
        /// </summary>
        [KRPCProperty]
        public OperationInclination OperationInclination {
            get { return operationInclination; }
        }

        /// <summary>
        /// The operation that matches velocities with the target.
        /// </summary>
        [KRPCProperty]
        public OperationKillRelVel OperationKillRelVel {
            get { return operationKillRelVel; }
        }

        /// <summary>
        /// The operation that intercepts the target at a chosen time.
        /// </summary>
        [KRPCProperty]
        public OperationLambert OperationLambert {
            get { return operationLambert; }
        }

        /// <summary>
        /// The operation that changes the longitude of the ascending node.
        /// </summary>
        [KRPCProperty]
        public OperationLan OperationLan {
            get { return operationLan; }
        }

        /// <summary>
        /// The operation that changes the surface longitude of the apsis.
        /// </summary>
        [KRPCProperty]
        public OperationLongitude OperationLongitude {
            get { return operationLongitude; }
        }

        /// <summary>
        /// The operation that returns from a moon.
        /// </summary>
        [KRPCProperty]
        public OperationMoonReturn OperationMoonReturn {
            get { return operationMoonReturn; }
        }

        /// <summary>
        /// The operation that changes the periapsis.
        /// </summary>
        [KRPCProperty]
        public OperationPeriapsis OperationPeriapsis {
            get { return operationPeriapsis; }
        }

        /// <summary>
        /// The operation that matches planes with the target.
        /// </summary>
        [KRPCProperty]
        public OperationPlane OperationPlane {
            get { return operationPlane; }
        }

        /// <summary>
        /// The operation that changes to a resonant orbit.
        /// </summary>
        [KRPCProperty]
        public OperationResonantOrbit OperationResonantOrbit {
            get { return operationResonantOrbit; }
        }

        /// <summary>
        /// The operation that changes the semi-major axis.
        /// </summary>
        [KRPCProperty]
        public OperationSemiMajor OperationSemiMajor {
            get { return operationSemiMajor; }
        }

        /// <summary>
        /// The operation that transfers to the stationary orbit of the body.
        /// </summary>
        [KRPCProperty]
        public OperationStationaryOrbit OperationStationaryOrbit {
            get { return operationStationaryOrbit; }
        }

        /// <summary>
        /// The operation that transfers to the target.
        /// </summary>
        [KRPCProperty]
        public OperationTransfer OperationTransfer {
            get { return operationTransfer; }
        }

        /// <summary>
        /// Execute the next maneuver node. Throws an exception if the vessel has no maneuver
        /// node.
        /// </summary>
        [KRPCMethod]
        public void ExecuteNextNode ()
        {
            NodeExecutor.ExecuteNextNode ();
        }

        /// <summary>
        /// Execute all the maneuver nodes. Throws an exception if the vessel has no maneuver
        /// node.
        /// </summary>
        [KRPCMethod]
        public void ExecuteAllNodes ()
        {
            NodeExecutor.ExecuteAllNodes ();
        }

        /// <summary>
        /// Stop executing the maneuver nodes.
        /// </summary>
        [KRPCMethod]
        public void AbortNodeExecution ()
        {
            NodeExecutor.Abort ();
        }

        /// <summary>
        /// The time to burn a change in velocity, and the time into that burn at which half
        /// of it is made, both in seconds. The node executor starts a burn that half-burn time
        /// before its node.
        /// </summary>
        /// <param name="deltaV">The change in velocity, in meters per second.</param>
        /// <remarks>
        /// MechJeb's estimate, from its stage statistics: the burn uses the stages in order,
        /// with the thrust limit on the current stage and the autostaging delays. With
        /// <see cref="RCSOnly"/>, it uses the RCS thrusters. The statistics update in the
        /// background, so just after the vessel changes the estimate can be for the vessel
        /// as it was.
        /// </remarks>
        [KRPCMethod]
        public Tuple<double, double> BurnDuration (double deltaV)
        {
            if (double.IsNaN (deltaV) || double.IsInfinity (deltaV) || deltaV < 0)
                throw new ArgumentException ("The change in velocity must be finite and not negative");
            return NodeExecutor.BurnDuration (deltaV);
        }

        /// <summary>
        /// Whether a maneuver node is being executed.
        /// </summary>
        [KRPCProperty]
        public bool ExecutingNode {
            get { return NodeExecutor.Executing; }
        }

        /// <summary>
        /// Whether to warp time to the burn.
        /// </summary>
        /// <remarks>
        /// The same setting as <see cref="RendezvousAutopilot.Autowarp"/>.
        /// </remarks>
        [KRPCProperty]
        public bool Autowarp {
            get { return NodeExecutor.Autowarp; }
            set { NodeExecutor.Autowarp = value; }
        }

        /// <summary>
        /// The time before the burn at which time warp stops, in seconds.
        /// </summary>
        [KRPCProperty]
        public double LeadTime {
            get { return NodeExecutor.LeadTime; }
            set { NodeExecutor.LeadTime = value; }
        }

        /// <summary>
        /// The time before the burn at which the first, coarse time warp stops, in seconds.
        /// </summary>
        /// <remarks>
        /// A burn further away than this is warped to in two steps: to this time before it,
        /// then to <see cref="LeadTime"/> once the vessel is aligned.
        /// </remarks>
        [KRPCProperty]
        public double InitialWarpLeadTime {
            get { return NodeExecutor.InitialWarpLeadTime; }
            set { NodeExecutor.InitialWarpLeadTime = value; }
        }

        /// <summary>
        /// The angle from the burn direction within which the burn starts, in degrees.
        /// </summary>
        [KRPCProperty]
        public double AlignedTolerance {
            get { return NodeExecutor.AlignedTolerance; }
            set { NodeExecutor.AlignedTolerance = value; }
        }

        /// <summary>
        /// The angle from the burn direction within which time warp to the burn starts, in
        /// degrees.
        /// </summary>
        [KRPCProperty]
        public double WarpAlignedTolerance {
            get { return NodeExecutor.WarpAlignedTolerance; }
            set { NodeExecutor.WarpAlignedTolerance = value; }
        }

        /// <summary>
        /// Whether to burn with the RCS thrusters in place of the engines.
        /// </summary>
        /// <remarks>
        /// The circularization of the <see cref="AscentType.Classic"/> ascent and the
        /// rendezvous autopilot turn it off before they burn.
        /// </remarks>
        [KRPCProperty]
        public bool RCSOnly {
            get { return NodeExecutor.RCSOnly; }
            set { NodeExecutor.RCSOnly = value; }
        }

        /// <summary>
        /// Whether to stop the vessel's roll before the burn.
        /// </summary>
        [KRPCProperty]
        public bool KillRollRotation {
            get { return NodeExecutor.KillRollRotation; }
            set { NodeExecutor.KillRollRotation = value; }
        }
    }
}
