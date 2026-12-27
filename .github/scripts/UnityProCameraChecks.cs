using System;
using System.Reflection;
using VRCLearn.GestureManagerPro.Control;
using UnityEngine;

// Deterministic camera placement and render-scope checks. Actual Game View focus,
// mouse capture, GPU output and SRP rendering still need interactive verification.
public static class UnityProCameraChecks
{
    public static void Run(Action<bool, string> check)
    {
        GameObject avatar = null;
        GameObject cameraObject = null;
        GameObject otherCameraObject = null;
        GameObject motorObject = null;
        GameObject wall = null;
        GameObject trigger = null;
        try
        {
            avatar = new GameObject("Pro validation camera avatar");
            // Millimeter camera booms need a well-conditioned viewport projection.
            // Large-world placement and orientation are checked separately below.
            avatar.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, 90f, 0f));
            cameraObject = new GameObject("Pro validation simulation camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            var preview = cameraObject.AddComponent<MotionPreviewCamera>();
            check(preview.PreviewCamera == camera && preview.Mode == SimulationViewMode.ThirdPerson,
                "Simulation camera preserves a third-person default and exposes its own Camera");
            preview.Target = avatar.transform;
            preview.ViewPosition = new Vector3(0f, 1.6f, 0.1f);
            preview.Mode = SimulationViewMode.FirstPerson;
            preview.Pitch = 20f;
            preview.ApplyView();
            check(Close(preview.transform.position, avatar.transform.TransformPoint(preview.ViewPosition)),
                "First-person camera uses the avatar-local descriptor view position");
            check(Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(20f, 90f, 0f)) < 0.001f,
                "Camera orientation combines avatar yaw and view pitch");
            check(Mathf.Abs(camera.nearClipPlane - 0.016f) < 0.0001f,
                "First-person near clipping follows the avatar height");

            preview.Mode = SimulationViewMode.ThirdPerson;
            preview.Pitch = 0f;
            preview.Distance = 3f;
            preview.ApplyView();
            var pivot = avatar.transform.position + Vector3.up * 1.6f;
            var offset = Quaternion.Euler(0f, 90f, 0f) * Vector3.back * 3f;
            check(Close(preview.transform.position, pivot + offset),
                "Third-person camera uses the body axis at the exact descriptor world height");
            CheckCentered(camera, pivot, check, "Default third-person framing");
            CheckCenteringSensitivity(camera, pivot, check);
            check(Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(0f, 90f, 0f)) < 0.001f,
                "Changing view mode preserves the avatar heading");
            preview.Distance = 0.02f;
            preview.ApplyView();
            check(Vector3.Distance(preview.transform.position, pivot + Quaternion.Euler(0f, 90f, 0f) * Vector3.back * 0.02f) < 0.000001f,
                "Close third-person placement approaches the body-axis pivot without moving sideways");
            CheckCentered(camera, pivot, check, "Close third-person framing");
            preview.Distance = 0.001f;
            preview.ApplyView();
            check(Mathf.Abs(Vector3.Distance(preview.transform.position, pivot) - 0.001f) < 0.000001f,
                "Positive near-pivot third-person distances are not clamped back to a tenth of a meter");
            CheckCentered(camera, pivot, check, "Positive near-pivot third-person framing");
            foreach (var heading in new[] { -90f, 0f, 45f, 135f })
            foreach (var pitch in new[] { -35f, 0f, 45f })
            foreach (var distance in new[] { 0.001f, 0.02f, 0.2f, 1f, 3f })
            {
                avatar.transform.rotation = Quaternion.Euler(0f, heading, 0f);
                preview.Pitch = pitch;
                preview.Distance = distance;
                preview.ApplyView();
                var expectedPosition = pivot + Quaternion.Euler(pitch, heading, 0f) * Vector3.back * distance;
                check(Vector3.Distance(preview.transform.position, expectedPosition) < 0.000001f,
                    $"Third-person placement at heading {heading}, pitch {pitch} and distance {distance}");
                CheckCentered(camera, avatar.transform.position + Vector3.up * 1.6f, check,
                    $"Third-person framing at heading {heading}, pitch {pitch} and distance {distance}");
            }
            avatar.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            preview.Pitch = 0f;
            preview.Distance = 3f;
            preview.ApplyView();

            CheckLargeWorldFraming(check);

            var bodyRotation = avatar.transform.rotation;
            foreach (var yaw in new[] { -135f, 0f, 150f })
            foreach (var pitch in new[] { -25f, 35f })
            foreach (var distance in new[] { 0.2f, 3f })
            {
                preview.YawOverride = yaw;
                preview.Pitch = pitch;
                preview.Distance = distance;
                preview.ApplyView();
                check(Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(pitch, yaw, 0f)) < 0.001f &&
                    Quaternion.Angle(avatar.transform.rotation, bodyRotation) < 0.001f,
                    $"Free-look camera yaw {yaw} and pitch {pitch} do not rotate the model at distance {distance}");
                CheckCentered(camera, avatar.transform.position + Vector3.up * 1.6f, check,
                    $"Free-look viewport at yaw {yaw}, pitch {pitch} and distance {distance}");
            }
            preview.ViewPosition = new Vector3(0.4f, 2.5f, 0.8f);
            preview.YawOverride = 35f;
            preview.Pitch = -15f;
            preview.Distance = 3f;
            preview.ApplyView();
            var independentPosition = preview.transform.position;
            var independentRotation = preview.transform.rotation;
            preview.ViewPosition = new Vector3(-0.7f, 2.5f, -1.1f);
            avatar.transform.rotation = Quaternion.Euler(0f, 130f, 0f);
            preview.ApplyView();
            check(Close(preview.transform.position, independentPosition) &&
                Quaternion.Angle(preview.transform.rotation, independentRotation) < 0.001f,
                "Descriptor X/Z offsets and level body yaw cannot shift an independent camera away from the body axis");
            var translation = new Vector3(1f, 0.5f, -2f);
            avatar.transform.position += translation;
            preview.ApplyView();
            check(Close(preview.transform.position, independentPosition + translation),
                "Body-axis third person follows actual root translation, including vertical movement");
            avatar.transform.position -= translation;
            avatar.transform.rotation = bodyRotation;
            preview.ViewPosition = new Vector3(0f, 1.6f, 0.1f);
            preview.YawOverride = 725f;
            preview.Pitch = 20f;
            preview.Distance = 3f;
            preview.ApplyView();
            var orbitRotation = preview.transform.rotation;
            var orbitPosition = preview.transform.position;
            avatar.transform.rotation = Quaternion.Euler(0f, 170f, 0f);
            preview.ApplyView();
            check(Quaternion.Angle(orbitRotation, Quaternion.Euler(20f, 5f, 0f)) < 0.001f &&
                Quaternion.Angle(preview.transform.rotation, orbitRotation) < 0.001f,
                "Free-look yaw wraps and stays independent when the avatar turns beneath the camera");
            check(Close(preview.transform.position, orbitPosition),
                "Turning the body below a free camera cannot shift its orbit through descriptor X/Z offsets");
            CheckCentered(camera, avatar.transform.position + Vector3.up * 1.6f, check,
                "Free-look framing after independent body turning");
            foreach (var yaw in new float?[] { null, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                preview.YawOverride = yaw;
                preview.ApplyView();
                check(Finite(preview.transform.position) &&
                    Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(20f, 170f, 0f)) < 0.001f,
                    "A missing or nonfinite free-look yaw falls back to the avatar heading");
            }
            preview.YawOverride = float.MaxValue;
            preview.ApplyView();
            check(Finite(preview.transform.position) && Finite(preview.transform.eulerAngles),
                "An extreme finite free-look yaw remains bounded without corrupting the camera transform");
            preview.YawOverride = -45f;
            preview.Mode = SimulationViewMode.FirstPerson;
            preview.ApplyView();
            check(Close(preview.transform.position, avatar.transform.TransformPoint(preview.ViewPosition)) &&
                Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(20f, 170f, 0f)) < 0.001f,
                "First-person placement ignores a retained free-look yaw override");
            preview.YawOverride = null;
            avatar.transform.rotation = bodyRotation;
            preview.Pitch = 0f;
            preview.Mode = SimulationViewMode.ThirdPerson;
            preview.ApplyView();

            check((int)SimulationViewMode.FirstPerson == 0 && (int)SimulationViewMode.ThirdPerson == 1 &&
                (int)SimulationViewMode.SceneCamera == 2, "Adding observer mode preserves existing view identifiers");
            preview.Mode = SimulationViewMode.SceneCamera;
            var observerPosition = preview.transform.position;
            var observerRotation = preview.transform.rotation;
            camera.nearClipPlane = 0.123f;
            avatar.transform.position += new Vector3(2f, 1f, 3f);
            preview.Pitch = 40f;
            preview.YawOverride = -70f;
            preview.ApplyView();
            check(Close(preview.transform.position, observerPosition) &&
                Quaternion.Angle(preview.transform.rotation, observerRotation) < 0.001f && camera.nearClipPlane == 0.123f,
                "Observer mode leaves externally supplied camera pose and projection independent of avatar movement and pitch");
            avatar.transform.position -= new Vector3(2f, 1f, 3f);
            preview.Pitch = 0f;
            preview.YawOverride = null;

            avatar.transform.localScale = Vector3.one * 2f;
            avatar.transform.rotation = Quaternion.Euler(10f, 90f, 5f);
            preview.Height = 3.2f;
            preview.Mode = SimulationViewMode.FirstPerson;
            preview.ApplyView();
            check(Close(preview.transform.position, avatar.transform.TransformPoint(preview.ViewPosition)),
                "First-person placement respects avatar scale and the full descriptor transform");
            check(Mathf.Abs(camera.nearClipPlane - 0.032f) < 0.0001f,
                "Larger avatars receive a proportionate near clipping distance");
            check(Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(0f, avatar.transform.eulerAngles.y, 0f)) < 0.001f,
                "Avatar body tilt does not roll the simulated view");

            preview.Mode = SimulationViewMode.ThirdPerson;
            preview.Pitch = 25f;
            preview.ApplyView();
            var scaledPivot = BodyAxisViewpoint(avatar.transform, preview.ViewPosition);
            CheckCentered(camera, scaledPivot, check, "Scaled and tilted avatar body-axis framing");
            check(Close(preview.transform.position, scaledPivot + preview.transform.rotation * Vector3.back * preview.Distance),
                "Third-person height uses the complete scaled and tilted descriptor transform while X/Z stay on the body axis");

            preview.Height = float.NaN;
            preview.Pitch = float.PositiveInfinity;
            preview.Distance = float.NegativeInfinity;
            preview.ViewPosition = new Vector3(float.NaN, 0f, 0f);
            preview.Mode = (SimulationViewMode)99;
            preview.ApplyView();
            check(Finite(preview.transform.position) && Finite(preview.transform.eulerAngles) &&
                camera.nearClipPlane > 0f && camera.nearClipPlane < 0.1f,
                "Invalid camera configuration falls back without corrupting transforms or clipping");
            preview.Height = -5f;
            preview.Distance = 0f;
            preview.Pitch = 500f;
            preview.ApplyView();
            check(Finite(preview.transform.position) && Vector3.Angle(preview.transform.forward, Vector3.down) >= 4f,
                "Nonpositive dimensions and excessive pitch remain bounded");

            avatar.transform.localScale = Vector3.one;
            avatar.transform.rotation = Quaternion.identity;
            preview.Height = 1.6f;
            preview.ViewPosition = new Vector3(0f, 1.6f, 0f);
            preview.Mode = SimulationViewMode.ThirdPerson;
            preview.Distance = 3f;
            preview.Pitch = 0f;
            pivot = avatar.transform.position + Vector3.up * 1.6f;
            offset = Vector3.back * 3f;
            var direction = offset.normalized;
            var self = Cube("Pro validation camera self collider", pivot + direction, Vector3.one * 0.4f);
            self.transform.SetParent(avatar.transform, true);
            motorObject = Cube("Pro validation camera motor collider", pivot + direction * 1.4f, Vector3.one * 0.4f);
            preview.IgnoredCollider = motorObject.GetComponent<Collider>();
            trigger = Cube("Pro validation camera trigger", pivot + direction * 1.8f, Vector3.one * 0.4f);
            trigger.GetComponent<Collider>().isTrigger = true;
            Physics.SyncTransforms();
            preview.ApplyView();
            check(Close(preview.transform.position, pivot + offset),
                "Camera collision ignores avatar descendants, the external motor and triggers");
            CheckCentered(camera, pivot, check, "Third-person framing with ignored colliders");
            wall = Cube("Pro validation camera obstruction", pivot + direction * 2.2f, Vector3.one * 0.4f);
            Physics.SyncTransforms();
            preview.ApplyView();
            check(Vector3.Distance(preview.transform.position, pivot) < 2f && Vector3.Distance(preview.transform.position, pivot) > 1f,
                "Third-person obstruction moves the camera in front of scene geometry");
            CheckCentered(camera, pivot, check, "Obstruction-shortened third-person framing");
            preview.YawOverride = 90f;
            preview.Pitch = 15f;
            wall.transform.position = pivot + Quaternion.Euler(15f, 90f, 0f) * Vector3.back * 2.2f;
            Physics.SyncTransforms();
            preview.ApplyView();
            check(Vector3.Distance(preview.transform.position, pivot) < 2f && Vector3.Distance(preview.transform.position, pivot) > 1f &&
                Quaternion.Angle(preview.transform.rotation, Quaternion.Euler(15f, 90f, 0f)) < 0.001f &&
                Quaternion.Angle(avatar.transform.rotation, Quaternion.identity) < 0.001f,
                "Free-look obstruction avoidance follows the independent camera direction without turning the model");
            CheckCentered(camera, pivot, check, "Obstruction-shortened free-look framing");
            preview.YawOverride = null;
            preview.Pitch = 0f;
            wall.transform.position = pivot + direction * 2.2f;
            Physics.SyncTransforms();
            preview.ApplyView();

            var visible = avatar.AddComponent<MeshRenderer>();
            var hidden = self.GetComponent<Renderer>();
            hidden.forceRenderingOff = true;
            var initialLayer = avatar.layer;
            var initialEnabled = visible.enabled;
            otherCameraObject = new GameObject("Pro validation other camera");
            var otherCamera = otherCameraObject.AddComponent<Camera>();
            otherCamera.enabled = false;
            otherCamera.nearClipPlane = 0.123f;
            otherCamera.depth = -7f;
            var otherPosition = otherCamera.transform.position;
            preview.Mode = SimulationViewMode.FirstPerson;
            preview.ApplyView();
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Selecting first-person does not hide renderers outside a render callback");
            RenderScope(preview, "BeginCameraRendering", otherCamera);
            check(!visible.forceRenderingOff, "Other camera callbacks leave the local avatar visible");
            RenderScope(preview, "EndCameraRendering", otherCamera);
            RenderScope(preview, "BeginCameraRendering", camera);
            check(visible.forceRenderingOff && hidden.forceRenderingOff,
                "First-person rendering hides the local avatar only for the simulation camera");
            RenderScope(preview, "BeginCameraRendering", otherCamera);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "A nested scene camera temporarily restores the original renderer visibility");
            RenderScope(preview, "EndCameraRendering", otherCamera);
            check(visible.forceRenderingOff, "Returning from a nested camera resumes first-person hiding");
            RenderScope(preview, "EndCameraRendering", camera);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Camera end restores each renderer's previous forceRenderingOff value");
            check(avatar.layer == initialLayer && visible.enabled == initialEnabled &&
                otherCamera.nearClipPlane == 0.123f && otherCamera.depth == -7f && otherCamera.transform.position == otherPosition,
                "First-person visibility leaves avatar layers, enabled flags and scene camera settings unchanged");

            RenderScope(preview, "BeginCameraRendering", camera);
            preview.Mode = SimulationViewMode.ThirdPerson;
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Switching to third-person restores renderer visibility immediately");
            preview.ApplyView();
            CheckCentered(camera, pivot, check, "Third-person framing after restoring first-person visibility");
            RenderScope(preview, "BeginCameraRendering", camera);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Obstruction-shortened third-person rendering preserves each renderer's original visibility");
            RenderScope(preview, "EndCameraRendering", camera);
            UnityEngine.Object.DestroyImmediate(wall);
            Physics.SyncTransforms();
            preview.ApplyView();
            check(Close(preview.transform.position, pivot + offset) && !visible.forceRenderingOff && hidden.forceRenderingOff,
                "Removing the obstruction restores the centered camera distance and leaves original renderer visibility intact");
            CheckCentered(camera, pivot, check, "Third-person framing after obstruction removal");
            preview.Distance = 0.001f;
            preview.ApplyView();
            RenderScope(preview, "BeginCameraRendering", camera);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "A positive near-pivot distance retains third-person visibility until the session selects first person");
            RenderScope(preview, "EndCameraRendering", camera);
            preview.Mode = SimulationViewMode.FirstPerson;
            RenderScope(preview, "BeginCameraRendering", camera);
            check(visible.forceRenderingOff, "The nearest first-person mode hides the avatar during its camera render");
            preview.Mode = SimulationViewMode.ThirdPerson;
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Returning outward from nearest first person immediately restores each renderer's original visibility");
            preview.Distance = 3f;
            preview.Mode = SimulationViewMode.SceneCamera;
            RenderScope(preview, "BeginCameraRendering", camera);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Observer rendering keeps the avatar visible and preserves pre-existing renderer hiding");
            RenderScope(preview, "EndCameraRendering", camera);
            preview.Mode = SimulationViewMode.FirstPerson;
            preview.HideAvatarInFirstPerson = false;
            RenderScope(preview, "BeginCameraRendering", camera);
            check(!visible.forceRenderingOff, "Optional first-person avatar hiding can be disabled");
            RenderScope(preview, "EndCameraRendering", camera);
            preview.HideAvatarInFirstPerson = true;
            RenderScope(preview, "BeginCameraRendering", camera);
            preview.ApplyView();
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "A new frame recovers visibility after an interrupted render callback pair");
            RenderScope(preview, "BeginCameraRendering", camera);
            preview.Target = null;
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Removing the camera target restores renderer visibility");
            var before = preview.transform.position;
            preview.ApplyView();
            check(Close(preview.transform.position, before), "A missing target leaves the camera transform stable");
            preview.Target = avatar.transform;
            RenderScope(preview, "BeginCameraRendering", camera);
            preview.enabled = false;
            if (!Application.isPlaying)
                typeof(MotionPreviewCamera).GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(preview, null);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Disabling the preview restores visibility without requiring a render end callback");
            preview.enabled = true;
            RenderScope(preview, "BeginCameraRendering", camera);
            if (!Application.isPlaying)
                typeof(MotionPreviewCamera).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(preview, null);
            UnityEngine.Object.DestroyImmediate(preview);
            check(!visible.forceRenderingOff && hidden.forceRenderingOff,
                "Destroying the preview restores visibility and releases render callbacks");
            CheckDescriptorHeight(check);
        }
        finally
        {
            if (cameraObject) UnityEngine.Object.DestroyImmediate(cameraObject);
            if (otherCameraObject) UnityEngine.Object.DestroyImmediate(otherCameraObject);
            if (wall) UnityEngine.Object.DestroyImmediate(wall);
            if (trigger) UnityEngine.Object.DestroyImmediate(trigger);
            if (motorObject) UnityEngine.Object.DestroyImmediate(motorObject);
            if (avatar) UnityEngine.Object.DestroyImmediate(avatar);
            Physics.SyncTransforms();
        }
    }

    private static void CheckDescriptorHeight(Action<bool, string> check)
    {
        GameObject parent = null;
        GameObject avatar = null;
        GameObject replacement = null;
        GameObject cameraObject = null;
        try
        {
            parent = new GameObject("Pro descriptor-height parent");
            parent.transform.SetPositionAndRotation(new Vector3(300f, 40f, 400f), Quaternion.Euler(15f, 30f, -10f));
            parent.transform.localScale = new Vector3(1.2f, 2f, 0.8f);
            avatar = new GameObject("Pro descriptor-height avatar");
            avatar.transform.SetParent(parent.transform, false);
            avatar.transform.localPosition = new Vector3(1f, 3f, -2f);
            avatar.transform.localRotation = Quaternion.Euler(20f, 45f, -15f);
            avatar.transform.localScale = new Vector3(0.8f, 1.3f, 1.7f);
            cameraObject = new GameObject("Pro descriptor-height camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            var preview = cameraObject.AddComponent<MotionPreviewCamera>();
            preview.Target = avatar.transform;
            preview.YawOverride = -65f;
            preview.Pitch = 17f;
            preview.Distance = 4f;
            foreach (var localView in new[] { new Vector3(0.4f, 0.6f, 0.8f), new Vector3(-0.3f, 1.6f, -0.9f), new Vector3(0.8f, 2.5f, 0.2f) })
            {
                preview.ViewPosition = localView;
                preview.ApplyView();
                var pivot = BodyAxisViewpoint(avatar.transform, localView);
                check(Close(preview.transform.position, pivot + preview.transform.rotation * Vector3.back * preview.Distance),
                    "Different descriptor heights immediately use complete world Y under parent rotation and nonuniform scale: " + localView);
                CheckCentered(camera, pivot, check, "Transformed descriptor-height framing");
                preview.Mode = SimulationViewMode.FirstPerson;
                preview.ApplyView();
                check(Close(preview.transform.position, avatar.transform.TransformPoint(localView)),
                    "First person retains the full descriptor X/Y/Z under the same transformed hierarchy");
                preview.Mode = SimulationViewMode.ThirdPerson;
            }
            preview.ViewPosition = new Vector3(0.2f, 1.1f, -0.4f);
            preview.ApplyView();
            var previous = preview.transform.position;
            avatar.transform.position += new Vector3(2f, 0.7f, -3f);
            preview.ApplyView();
            check(Close(preview.transform.position, previous + new Vector3(2f, 0.7f, -3f)),
                "Descriptor-height framing follows root translation and jumping exactly");
            var pivotBefore = BodyAxisViewpoint(avatar.transform, preview.ViewPosition);
            var cameraBefore = preview.transform.position;
            preview.Height = 20f;
            preview.ApplyView();
            check(Close(preview.transform.position, cameraBefore) && camera.nearClipPlane == 0.1f,
                "Capsule height and near clipping cannot add an offset to the descriptor-height pivot");

            var hat = Cube("Pro oversized camera-irrelevant hat", Vector3.zero, new Vector3(8f, 30f, 8f));
            hat.transform.SetParent(avatar.transform, false);
            hat.transform.localPosition = new Vector3(0f, 20f, 0f);
            hat.GetComponent<Collider>().enabled = false;
            var arm = Cube("Pro raised camera-irrelevant arm", Vector3.zero, new Vector3(0.3f, 5f, 0.3f));
            arm.transform.SetParent(avatar.transform, false);
            arm.transform.localPosition = new Vector3(1f, 5f, 0f);
            arm.GetComponent<Collider>().enabled = false;
            var renderer = hat.GetComponent<Renderer>();
            renderer.localBounds = new Bounds(Vector3.up * 500f, Vector3.one * 1000f);
            var meshCount = Resources.FindObjectsOfTypeAll<Mesh>().Length;
            foreach (var state in new[] { 0, 1, 2, 3 })
            {
                renderer.enabled = state != 1;
                hat.SetActive(state != 2);
                arm.transform.localPosition += Vector3.up * 10f;
                renderer.localBounds = new Bounds(Vector3.up * (state + 1) * 500f, Vector3.one * 1000f);
                preview.ApplyView();
                check(Close(preview.transform.position, cameraBefore),
                    "Oversized hats, raised arms, renderer bounds, and renderer visibility cannot change framing, state " + state);
                CheckCentered(camera, pivotBefore, check, "Geometry-independent descriptor framing");
            }
            check(Resources.FindObjectsOfTypeAll<Mesh>().Length == meshCount,
                "Third-person placement creates no temporary meshes while geometry and visibility change");
            var stable = preview.transform.position;
            preview.ViewPosition += Vector3.up * 0.5f;
            preview.ApplyView();
            var heightChange = avatar.transform.TransformVector(Vector3.up * 0.5f).y;
            check(Close(preview.transform.position, stable + Vector3.up * heightChange),
                "A viewpoint height edit takes effect on the next ApplyView without a geometry cache");
            replacement = new GameObject("Pro replacement descriptor-height target");
            replacement.transform.SetPositionAndRotation(new Vector3(320f, 75f, 410f), Quaternion.Euler(-10f, 140f, 8f));
            replacement.transform.localScale = new Vector3(2f, 0.6f, 1.2f);
            preview.Target = replacement.transform;
            preview.ViewPosition = new Vector3(0.7f, 2f, -0.3f);
            preview.ApplyView();
            CheckCentered(camera, BodyAxisViewpoint(replacement.transform, preview.ViewPosition), check,
                "Replacing the target immediately uses its own world descriptor height and root axis");
        }
        finally
        {
            if (cameraObject) UnityEngine.Object.DestroyImmediate(cameraObject);
            if (replacement) UnityEngine.Object.DestroyImmediate(replacement);
            if (parent) UnityEngine.Object.DestroyImmediate(parent);
            if (avatar) UnityEngine.Object.DestroyImmediate(avatar);
            Physics.SyncTransforms();
        }
    }

    private static Vector3 BodyAxisViewpoint(Transform target, Vector3 viewPosition) =>
        new Vector3(target.position.x, target.TransformPoint(viewPosition).y, target.position.z);

    private static GameObject Cube(string name, Vector3 position, Vector3 scale)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        return cube;
    }

    private static void RenderScope(MotionPreviewCamera preview, string method, Camera camera) =>
        typeof(MotionPreviewCamera).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(preview, new object[] { camera });

    private static void CheckCenteringSensitivity(Camera camera, Vector3 pivot, Action<bool, string> check)
    {
        var position = camera.transform.position;
        var rotation = camera.transform.rotation;
        var distance = Vector3.Distance(position, pivot);
        try
        {
            camera.transform.rotation = Quaternion.Euler(0f, 1f, 0f) * rotation;
            check(!IsCentered(camera.WorldToViewportPoint(pivot)), "Centering rejects a one-degree view direction error");
            camera.transform.SetPositionAndRotation(position + rotation * Vector3.right * distance * 0.01f, rotation);
            check(!IsCentered(camera.WorldToViewportPoint(pivot)), "Centering rejects a lateral camera offset");
            camera.transform.position = pivot + rotation * Vector3.forward * distance;
            check(!IsCentered(camera.WorldToViewportPoint(pivot)), "Centering rejects a pivot behind the camera");
            camera.transform.position = position;
            var shifted = camera.projectionMatrix;
            shifted.m02 += 0.02f;
            camera.projectionMatrix = shifted;
            check(!IsCentered(camera.WorldToViewportPoint(pivot)), "Centering rejects an offset projection center");
        }
        finally
        {
            camera.transform.SetPositionAndRotation(position, rotation);
            camera.ResetProjectionMatrix();
        }
    }

    private static void CheckLargeWorldFraming(Action<bool, string> check)
    {
        var target = new GameObject("Pro validation large-world camera target");
        var cameraObject = new GameObject("Pro validation large-world camera");
        try
        {
            var camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            // A disabled camera otherwise inherits the editor window's aspect ratio.
            // Keep the projection identical across batch-mode layouts.
            camera.aspect = 16f / 9f;
            var preview = cameraObject.AddComponent<MotionPreviewCamera>();
            preview.Target = target.transform;
            preview.ViewPosition = Vector3.up * 1.6f;
            foreach (var origin in new[] { new Vector3(600f, 20f, 900f), new Vector3(-600f, 20f, -900f) })
            foreach (var yaw in new[] { -90f, 0f, 45f, 90f, 135f })
            foreach (var pitch in new[] { -35f, 0f, 45f })
            foreach (var distance in new[] { 0.001f, 0.02f, 0.2f, 3f })
            {
                target.transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, yaw, 0f));
                preview.Pitch = pitch;
                preview.Distance = distance;
                preview.ApplyView();
                var pivot = origin + Vector3.up * 1.6f;
                var expectedRotation = Quaternion.Euler(pitch, yaw, 0f);
                var expectedPosition = pivot + expectedRotation * Vector3.back * distance;
                // World-space float rounding is an absolute placement error. Dividing
                // it by a millimeter depth makes native viewport projection unstable.
                var magnitude = Mathf.Max(Mathf.Abs(pivot.x), Mathf.Abs(pivot.y), Mathf.Abs(pivot.z));
                var tolerance = Mathf.Max(0.000001f, magnitude * 1.1920929e-7f);
                var label = $"Large-world framing at {origin}, yaw {yaw}, pitch {pitch}, distance {distance}";
                check(Vector3.Distance(camera.transform.position, expectedPosition) <= tolerance,
                    label + " preserves the requested orbit within world-coordinate float precision");
                check((camera.transform.forward - expectedRotation * Vector3.forward).sqrMagnitude < 1e-8f &&
                    (camera.transform.up - expectedRotation * Vector3.up).sqrMagnitude < 1e-8f,
                    label + " preserves view direction and roll independently of the placement tolerance");
                if (distance >= 0.2f) CheckCentered(camera, pivot, check, label);
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(cameraObject);
            UnityEngine.Object.DestroyImmediate(target);
        }
    }

    private static void CheckCentered(Camera camera, Vector3 viewpoint, Action<bool, string> check, string label)
    {
        var viewport = camera.WorldToViewportPoint(viewpoint);
        check(IsCentered(viewport),
            label + " keeps the descriptor-height body-axis pivot at viewport center: " + viewport.ToString("F8"));
    }
    private static bool IsCentered(Vector3 viewport) =>
        viewport.z > 0f && Mathf.Abs(viewport.x - 0.5f) < 0.001f && Mathf.Abs(viewport.y - 0.5f) < 0.001f;
    private static bool Close(Vector3 left, Vector3 right) => Vector3.Distance(left, right) < 0.001f;
    private static bool Finite(Vector3 value) => !float.IsNaN(value.x) && !float.IsNaN(value.y) && !float.IsNaN(value.z) &&
        !float.IsInfinity(value.x) && !float.IsInfinity(value.y) && !float.IsInfinity(value.z);
}
