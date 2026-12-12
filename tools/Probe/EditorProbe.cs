using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Brutal.GlfwApi;
using Brutal.ImGuiApi;
using Brutal.Numerics;
using HarmonyLib;
using KSA;
using KSA.Kfs;
using RenderCore.Input;

internal static class EditorProbe
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void CheckInputAndViewport(string game, Type mod)
    {
        var viewport = (GameViewport)RuntimeHelpers.GetUninitializedObject(typeof(GameViewport));
        var camera = (Camera)RuntimeHelpers.GetUninitializedObject(typeof(Camera));
        camera.ScreenSize = new float2(1200, 800);
        AccessTools.Field(typeof(GameViewport), "<BaseCamera>k__BackingField").SetValue(viewport, camera);
        AccessTools.Property(typeof(GameViewport), "Size").SetValue(viewport, new int2(600, 400));
        AccessTools.Property(typeof(ViewportBase), "Position").SetValue(viewport, new float2(100, 50));
        var contains = AccessTools.Method(mod, "InsideViewport").CreateDelegate<Func<IViewport, float2, bool>>();
        if (!contains(viewport, new float2(1299, 849)) || contains(viewport, new float2(1300, 850))
            || contains(viewport, new float2(99, 50)))
            throw new Exception("Hover/Tab bounds must use the displayed image and its screen origin");
        Console.WriteLine("PASS offset viewport with display size twice the render size");

        NativeLibrary.SetDllImportResolver(typeof(ImGui).Assembly, (name, _, _) =>
            name.Contains("imgui", StringComparison.OrdinalIgnoreCase)
                ? NativeLibrary.Load(Path.Combine(game, "imgui.dll")) : IntPtr.Zero);
        var context = ImGui.CreateContext(default);
        var activeFrame = AccessTools.Field(typeof(KfsTextBoxWidget), "_activeFrame");
        var previousFrame = activeFrame.GetValue(null);
        var previousEditor = KSA.Program.Editor;
        try
        {
            var editor = (VehicleEditor)RuntimeHelpers.GetUninitializedObject(typeof(VehicleEditor));
            var part = (Part)RuntimeHelpers.GetUninitializedObject(typeof(Part));
            part.Grabbed = true;
            editor.Highlighted = part;
            KSA.Program.Editor = editor;
            activeFrame.SetValue(null, ImGui.GetFrameCount() - 1);
            var tab = AccessTools.Method(mod, "HandleTab")
                .CreateDelegate<Func<GlfwWindow, GlfwKey, GlfwKeyAction, GlfwModifier, bool>>();
            var window = (GlfwWindow)RuntimeHelpers.GetUninitializedObject(typeof(GlfwWindow));
            if (!KfsTextBoxWidget.IsTyping || ImGui.GetIO().WantCaptureKeyboard || ImGui.GetIO().WantTextInput
                || tab(window, GlfwKey.Tab, GlfwKeyAction.Press, default)
                || tab(window, GlfwKey.Tab, GlfwKeyAction.Release, default))
                throw new Exception("kFS typing must keep both edges of a fresh Tab press");
            Console.WriteLine("PASS kFS retains Tab through its native typing grace frame");

            var editorKey = AccessTools.Method(AccessTools.Inner(mod, "EditorKey"), "Prefix");
            AccessTools.Field(mod, "recovery").SetValue(null, true);
            foreach (var modifier in new[] { GlfwModifier.Shift, GlfwModifier.Control, GlfwModifier.Alt })
            {
                var press = new GlfwKeyEvent(window, GlfwKeyAction.Press, GlfwKey.Tab, modifier);
                if (tab(window, GlfwKey.Tab, GlfwKeyAction.Press, modifier)
                    || !(bool)editorKey.Invoke(null, [press, false, null])!)
                    throw new Exception($"NodeLock consumed {modifier}+Tab during recovery");
            }
            var owned = AccessTools.Field(mod, "ownedTab");
            owned.SetValue(null, true);
            AccessTools.Method(mod, "ResetLock").Invoke(null, null);
            if (!tab(window, GlfwKey.Tab, GlfwKeyAction.Release, default) || (bool)owned.GetValue(null)!)
                throw new Exception("A placement reset lost the release of an owned Tab");
            Console.WriteLine("PASS modified Tab reaches the editor and claimed Tab release survives placement reset");
        }
        finally
        {
            KSA.Program.Editor = previousEditor;
            activeFrame.SetValue(null, previousFrame);
            ImGui.DestroyContext(context);
        }
    }
}
