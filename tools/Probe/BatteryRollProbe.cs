using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Brutal.GlfwApi;
using Brutal.Numerics;
using HarmonyLib;
using KSA;
using RenderCore.Input;

internal static class BatteryRollProbe
{
    private static T Fixture<T>() where T : class => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

    internal static void Check(string game, Type mod)
    {
        var mainViewport = AccessTools.Field(typeof(ViewportRegistry), "_mainViewport");
        var previous = mainViewport.GetValue(null);
        try
        {
            mainViewport.SetValue(null, Fixture<GameViewport>());
            var stock = XDocument.Load(Path.Combine(game, "Content/Core/CoreElectricalAAssets.xml"));
            foreach (string size in new[] { "Small", "Medium" })
            {
                string id = $"CoreElectricalA_Prefab_RadialBattery{size}V1A";
                var battery = stock.Root!.Elements("Part").Single(p => (string?)p.Attribute("Id") == id);
                var transform = battery.Element("Connectors")!.Elements("Connector").Single().Element("Transform")!;
                CheckBattery(mod, (double)transform.Element("Position")!.Attribute("Z")!,
                    (double)transform.Element("Rotation")!.Attribute("Y")!);
                Console.WriteLine($"PASS {size} battery Q/E and Shift+Q/E on side-facing and angled mounts");
            }
        }
        finally
        {
            AccessTools.Method(mod, "ResetLock").Invoke(null, null);
            mainViewport.SetValue(null, previous);
        }
    }

    private static void CheckBattery(Type mod, double offset, double mountAngle)
    {
        var editor = Fixture<VehicleEditor>();
        var part = Fixture<Part>();
        var source = Fixture<Part.Connector>();
        var socket = Fixture<Part.Connector>();
        source.Parent = part;
        source.PositionParentAsmb = new double3(0, 0, offset);
        source.Asmb2ParentAsmb = doubleQuat.CreateFromAxisAngle(double3.UnitY, mountAngle);
        source.Scale = socket.Scale = new double3(.25);
        part.Connectors = [source];
        part.Grabbed = true;
        part.Asmb2ParentAsmbSafe = doubleQuat.CreateFromAxisAngle(double3.UnitX, .37);
        editor.Highlighted = part;
        AccessTools.Field(typeof(VehicleEditor), "Symmetries").SetValue(editor, new[] { 1 });
        AccessTools.Field(typeof(VehicleEditor), "_connectorSnappedConnector").SetValue(editor, source);
        socket.Parent = Fixture<Part>();
        socket.Parent.Connectors = [socket];
        socket.Parent.PositionParentAsmb = new double3(4, 3, -2);
        socket.Asmb2ParentAsmb = doubleQuat.Identity;
        var window = Fixture<GlfwWindow>();
        var nativeSeat = AccessTools.Method(typeof(VehicleEditor).Assembly.GetType("KSA.EditorSnapMath"), "SeatStack");
        var seatInput = nativeSeat.GetParameters()[0].ParameterType.GetElementType()!;
        var poseRotation = nativeSeat.ReturnType.GetProperty("Rotation")!;
        var posePosition = nativeSeat.ReturnType.GetProperty("Position")!;
        var makeTarget = AccessTools.Method(mod, "MakeTarget");
        AccessTools.Field(mod, "lockedRoot").SetValue(null, part);
        AccessTools.Field(mod, "source").SetValue(null, source);
        AccessTools.Field(mod, "destination").SetValue(null, socket);
        foreach (double slope in new[] { 0.0, Math.PI / 4 })
        {
            socket.Parent.Asmb2ParentAsmb = doubleQuat.CreateFromAxisAngle(double3.UnitY, slope);
            part.GrabbedUserRotation = doubleQuat.CreateFromAxisAngle(double3.UnitZ, -.43);
            var start = part.GrabbedUserRotation * part.Asmb2ParentAsmbSafe;
            var input = Activator.CreateInstance(seatInput, double3.Zero, start, part.Asmb2ParentAsmbSafe,
                part.GrabbedUserRotation, source.PositionParentAsmb, source.Asmb2ParentAsmb,
                socket.PositionVehicleAsmb, socket.Asmb2VehicleAsmb);
            var expected = (doubleQuat)poseRotation.GetValue(nativeSeat.Invoke(null, [input]))!;
            AccessTools.Field(mod, "orientationAtLock").SetValue(null, expected);
            AccessTools.Field(mod, "userRotationAtLock").SetValue(null, part.GrabbedUserRotation);
            var axis = -double3.UnitX.Transform(socket.Asmb2VehicleAsmb);
            foreach (var (key, fine) in new[] { (GlfwKey.Q,false), (GlfwKey.E,true), (GlfwKey.Q,true), (GlfwKey.E,false) })
            {
                var press = new GlfwKeyEvent(window, GlfwKeyAction.Press, key, fine ? GlfwModifier.Shift : 0);
                if (!editor.OnKey(press)) throw new Exception($"Native editor did not handle {key}");
                var target = makeTarget.Invoke(null, [editor])!;
                var pose = target.GetType().GetProperty("Seat")!.GetValue(target);
                var rotation = (doubleQuat)poseRotation.GetValue(pose)!;
                var position = (double3)posePosition.GetValue(pose)!;
                double angle = (key == GlfwKey.Q ? -1 : 1) * Math.PI / (fine ? 36 : 2);
                expected = doubleQuat.CreateFromAxisAngle(axis, angle) * expected;
                if (Math.Abs(doubleQuat.Dot(rotation, expected)) < 1 - 1e-12
                    || (position + source.PositionParentAsmb.Transform(rotation) - socket.PositionVehicleAsmb).LengthSquared() > 1e-18
                    || (bool)AccessTools.Field(mod, "sideUnavailable").GetValue(null)!)
                    throw new Exception($"Locked battery lost its seated roll on {key} (fine={fine}, slope={slope})");
            }
            foreach (var key in new[] { GlfwKey.W, GlfwKey.S, GlfwKey.A, GlfwKey.D, GlfwKey.W })
            {
                editor.OnKey(new GlfwKeyEvent(window, GlfwKeyAction.Press, key, 0));
                var target = makeTarget.Invoke(null, [editor])!;
                var pose = target.GetType().GetProperty("Seat")!.GetValue(target);
                var rotation = (doubleQuat)poseRotation.GetValue(pose)!;
                var normal = double3.UnitX.Transform(source.Asmb2ParentAsmb).Transform(rotation);
                if (double3.Dot(normal, axis) < 1 - 1e-8)
                    throw new Exception($"Ordinary {key} tilted the battery off its mount");
            }
            editor.OnKey(new GlfwKeyEvent(window, GlfwKeyAction.Press, GlfwKey.W, GlfwModifier.Shift));
            var fineTarget = makeTarget.Invoke(null, [editor])!;
            var finePose = fineTarget.GetType().GetProperty("Seat")!.GetValue(fineTarget);
            var fineRotation = (doubleQuat)poseRotation.GetValue(finePose)!;
            var fineNormal = double3.UnitX.Transform(source.Asmb2ParentAsmb).Transform(fineRotation);
            if (Math.Abs(double3.Dot(fineNormal, axis) - Math.Cos(Math.PI / 36)) > 1e-6)
                throw new Exception("Shift+W should allow a five-degree battery tilt");
        }
    }
}
