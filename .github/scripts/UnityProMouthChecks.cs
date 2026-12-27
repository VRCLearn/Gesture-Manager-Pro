using System;
using System.Reflection;
using UnityEngine;
using VRCLearn.GestureManagerPro;
using VRCLearn.GestureManagerPro.Editor.Modules.Vrc3;
using VRCLearn.GestureManagerPro.Extensions.Editor;
using VRC.SDK3.Avatars.Components;
using LipSyncStyle = VRC.SDKBase.VRC_AvatarDescriptor.LipSyncStyle;
using Object = UnityEngine.Object;

// Drive the render side of the microphone session without opening an input device.
public static class UnityProMouthChecks
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    public static void Run(Action<bool, string> check)
    {
        var avatar = new GameObject("Mouth test", typeof(Animator));
        var manager = new GameObject("Manager").AddComponent<GestureManager>();
        var first = new Mesh();
        var second = new Mesh();
        var sessionType = typeof(MicrophoneLipSync).Assembly.GetType("VRCLearn.GestureManagerPro.Extensions.Editor.LipSyncSession", true);
        var session = (IDisposable)Activator.CreateInstance(sessionType, true);
        try
        {
            var descriptor = avatar.AddComponent<VRCAvatarDescriptor>();
            var module = new ModuleVrc3(descriptor) { Active = true };
            manager.Module = module;
            void Begin()
            {
                sessionType.GetField("_manager", Flags).SetValue(session, manager);
                sessionType.GetField("_module", Flags).SetValue(session, module);
                sessionType.GetMethod("CaptureMouth", Flags).Invoke(session, null);
                sessionType.GetField("_running", Flags).SetValue(session, true);
                sessionType.GetField("_hasFrame", Flags).SetValue(session, true);
            }
            void Apply() => sessionType.GetMethod("ApplyFrame", Flags).Invoke(session, null);

            var jaw = new GameObject("Jaw").transform;
            jaw.SetParent(avatar.transform, false);
            avatar.transform.rotation = Quaternion.Euler(15f, 62f, 0f);
            descriptor.lipSync = LipSyncStyle.JawFlapBone;
            descriptor.lipSyncJawBone = jaw;
            descriptor.lipSyncJawClosed = Quaternion.identity;
            descriptor.lipSyncJawOpen = Quaternion.Euler(30f, 0f, 0f);
            typeof(ModuleVrc3).GetMethod("SetViseVisual", Flags).Invoke(module, new object[] { 1 });
            check(Quaternion.Angle(jaw.localRotation, descriptor.lipSyncJawOpen) < 0.1f, "Manual jaw poses use parent space");
            Begin();
            sessionType.GetField("_voice", Flags).SetValue(session, 0.5f);
            Apply();
            check(Quaternion.Angle(jaw.localRotation, Quaternion.Euler(15f, 0f, 0f)) < 0.1f, "Microphone jaw interpolation uses parent space");
            avatar.transform.rotation = Quaternion.Euler(0f, -40f, 0f);
            session.Dispose();
            check(Quaternion.Angle(jaw.localRotation, descriptor.lipSyncJawOpen) < 0.1f, "Stopping restores the local jaw after turning");

            var face = avatar.AddComponent<SkinnedMeshRenderer>();
            var delta = new[] { Vector3.up };
            first.vertices = second.vertices = new[] { Vector3.zero };
            first.AddBlendShapeFrame("mouth", 100f, delta, null, null);
            second.AddBlendShapeFrame("eyes", 100f, delta, null, null);
            second.AddBlendShapeFrame("mouth", 100f, delta, null, null);
            descriptor.lipSync = LipSyncStyle.VisemeBlendShape;
            descriptor.VisemeSkinnedMesh = face;
            descriptor.VisemeBlendShapes = new[] { "mouth" };
            face.sharedMesh = first;
            Begin();
            face.sharedMesh = null;
            Apply();
            face.sharedMesh = second;
            face.SetBlendShapeWeight(0, 12f);
            face.SetBlendShapeWeight(1, 23f);
            ((float[])sessionType.GetField("_weights", Flags).GetValue(session))[0] = 0.75f;
            Apply();
            check(face.GetBlendShapeWeight(0) == 12f && face.GetBlendShapeWeight(1) == 75f, "A replacement face resolves visemes by name");
            session.Dispose();
            check(face.GetBlendShapeWeight(0) == 12f && face.GetBlendShapeWeight(1) == 23f, "Restore only the replacement mesh's original mouth weights");
        }
        finally
        {
            session.Dispose();
            manager.Module = null;
            Object.DestroyImmediate(manager.gameObject);
            Object.DestroyImmediate(avatar);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }
    }
}
