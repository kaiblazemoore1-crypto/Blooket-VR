using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Renders actual Quest hand-tracking joints when available. If the player
    /// is using Touch controllers instead, it shows a simple stylized hand
    /// attached to each tracked controller so the player's hands are not absent.
    ///
    /// Hand tracking data is used only to position and render the player's
    /// in-game hands. It is not recorded or sent to a server.
    /// </summary>
    public class VisibleXRHands : MonoBehaviour
    {
        private XRHandSubsystem handSubsystem;
        private readonly List<XRHandSubsystem> handSubsystems = new List<XRHandSubsystem>();
        private readonly List<InputDevice> controllers = new List<InputDevice>();

        private TrackedHandVisual leftTrackedHand;
        private TrackedHandVisual rightTrackedHand;
        private ControllerHandVisual leftControllerHand;
        private ControllerHandVisual rightControllerHand;

        private Camera headCamera;
        private Material handMaterial;
        private Material controllerHandMaterial;

        private void Awake()
        {
            handMaterial = CreateMaterial(new Color(0.82f, 0.67f, 0.55f));
            controllerHandMaterial = CreateMaterial(new Color(0.88f, 0.73f, 0.60f));

            leftTrackedHand = new TrackedHandVisual("Left Tracked Hand", handMaterial);
            rightTrackedHand = new TrackedHandVisual("Right Tracked Hand", handMaterial);
            leftControllerHand = new ControllerHandVisual("Left Controller Hand", controllerHandMaterial, -1f);
            rightControllerHand = new ControllerHandVisual("Right Controller Hand", controllerHandMaterial, 1f);

            headCamera = Camera.main;
        }

        private void OnDestroy()
        {
            leftTrackedHand?.Dispose();
            rightTrackedHand?.Dispose();
            leftControllerHand?.Dispose();
            rightControllerHand?.Dispose();

            if (handMaterial != null) Destroy(handMaterial);
            if (controllerHandMaterial != null) Destroy(controllerHandMaterial);
        }

        private void Update()
        {
            if (headCamera == null)
                headCamera = Camera.main;

            if (headCamera == null || !TryGetTrackingOrigin(out Vector3 originPosition, out Quaternion originRotation))
            {
                SetAllHandsHidden();
                return;
            }

            FindHandSubsystem();
            bool leftTracked = false;
            bool rightTracked = false;

            if (handSubsystem != null && handSubsystem.running)
            {
                leftTracked = leftTrackedHand.Update(handSubsystem.leftHand, originPosition, originRotation);
                rightTracked = rightTrackedHand.Update(handSubsystem.rightHand, originPosition, originRotation);
            }
            else
            {
                leftTrackedHand.SetVisible(false);
                rightTrackedHand.SetVisible(false);
            }

            UpdateControllerFallbacks(originPosition, originRotation, leftTracked, rightTracked);
        }

        private void FindHandSubsystem()
        {
            if (handSubsystem != null && handSubsystem.running)
                return;

            handSubsystem = null;
            handSubsystems.Clear();
            SubsystemManager.GetSubsystems(handSubsystems);

            for (int i = 0; i < handSubsystems.Count; i++)
            {
                if (handSubsystems[i] != null && handSubsystems[i].running)
                {
                    handSubsystem = handSubsystems[i];
                    break;
                }
            }
        }

        private bool TryGetTrackingOrigin(out Vector3 originPosition, out Quaternion originRotation)
        {
            originPosition = Vector3.zero;
            originRotation = Quaternion.identity;

            InputDevice head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (!head.isValid)
                return false;

            if (!head.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 headLocalPosition))
                return false;

            if (!head.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion headLocalRotation))
                return false;

            originRotation = headCamera.transform.rotation * Quaternion.Inverse(headLocalRotation);
            originPosition = headCamera.transform.position - originRotation * headLocalPosition;
            return true;
        }

        private void UpdateControllerFallbacks(
            Vector3 originPosition,
            Quaternion originRotation,
            bool leftHandTracked,
            bool rightHandTracked)
        {
            controllers.Clear();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, controllers);

            bool leftControllerTracked = false;
            bool rightControllerTracked = false;

            for (int i = 0; i < controllers.Count; i++)
            {
                InputDevice device = controllers[i];
                if (!device.isValid ||
                    !device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition) ||
                    !device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation))
                    continue;

                Vector3 worldPosition = originPosition + originRotation * localPosition;
                Quaternion worldRotation = originRotation * localRotation;

                if ((device.characteristics & InputDeviceCharacteristics.Left) != 0)
                {
                    if (!leftHandTracked)
                    {
                        leftControllerHand.SetPose(worldPosition, worldRotation);
                        leftControllerTracked = true;
                    }
                }
                else if ((device.characteristics & InputDeviceCharacteristics.Right) != 0)
                {
                    if (!rightHandTracked)
                    {
                        rightControllerHand.SetPose(worldPosition, worldRotation);
                        rightControllerTracked = true;
                    }
                }
            }

            leftControllerHand.SetVisible(!leftHandTracked && leftControllerTracked);
            rightControllerHand.SetVisible(!rightHandTracked && rightControllerTracked);
        }

        private void SetAllHandsHidden()
        {
            leftTrackedHand?.SetVisible(false);
            rightTrackedHand?.SetVisible(false);
            leftControllerHand?.SetVisible(false);
            rightControllerHand?.SetVisible(false);
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");

            var material = new Material(shader);
            material.color = color;
            return material;
        }

        private sealed class TrackedHandVisual
        {
            private readonly GameObject root;
            private readonly Transform palm;
            private readonly List<BoneVisual> bones = new List<BoneVisual>();

            private static readonly JointBone[] BoneLayout =
            {
                new JointBone(XRHandJointID.Wrist, XRHandJointID.Palm, 0.012f),
                new JointBone(XRHandJointID.Palm, XRHandJointID.IndexMetacarpal, 0.012f),
                new JointBone(XRHandJointID.IndexMetacarpal, XRHandJointID.IndexProximal, 0.010f),
                new JointBone(XRHandJointID.IndexProximal, XRHandJointID.IndexIntermediate, 0.009f),
                new JointBone(XRHandJointID.IndexIntermediate, XRHandJointID.IndexDistal, 0.008f),
                new JointBone(XRHandJointID.IndexDistal, XRHandJointID.IndexTip, 0.007f),

                new JointBone(XRHandJointID.Palm, XRHandJointID.MiddleMetacarpal, 0.012f),
                new JointBone(XRHandJointID.MiddleMetacarpal, XRHandJointID.MiddleProximal, 0.010f),
                new JointBone(XRHandJointID.MiddleProximal, XRHandJointID.MiddleIntermediate, 0.009f),
                new JointBone(XRHandJointID.MiddleIntermediate, XRHandJointID.MiddleDistal, 0.008f),
                new JointBone(XRHandJointID.MiddleDistal, XRHandJointID.MiddleTip, 0.007f),

                new JointBone(XRHandJointID.Palm, XRHandJointID.RingMetacarpal, 0.012f),
                new JointBone(XRHandJointID.RingMetacarpal, XRHandJointID.RingProximal, 0.010f),
                new JointBone(XRHandJointID.RingProximal, XRHandJointID.RingIntermediate, 0.009f),
                new JointBone(XRHandJointID.RingIntermediate, XRHandJointID.RingDistal, 0.008f),
                new JointBone(XRHandJointID.RingDistal, XRHandJointID.RingTip, 0.007f),

                new JointBone(XRHandJointID.Palm, XRHandJointID.LittleMetacarpal, 0.011f),
                new JointBone(XRHandJointID.LittleMetacarpal, XRHandJointID.LittleProximal, 0.009f),
                new JointBone(XRHandJointID.LittleProximal, XRHandJointID.LittleIntermediate, 0.008f),
                new JointBone(XRHandJointID.LittleIntermediate, XRHandJointID.LittleDistal, 0.007f),
                new JointBone(XRHandJointID.LittleDistal, XRHandJointID.LittleTip, 0.0065f),

                new JointBone(XRHandJointID.Palm, XRHandJointID.ThumbMetacarpal, 0.013f),
                new JointBone(XRHandJointID.ThumbMetacarpal, XRHandJointID.ThumbProximal, 0.011f),
                new JointBone(XRHandJointID.ThumbProximal, XRHandJointID.ThumbDistal, 0.009f),
                new JointBone(XRHandJointID.ThumbDistal, XRHandJointID.ThumbTip, 0.008f)
            };

            public TrackedHandVisual(string name, Material material)
            {
                root = new GameObject(name);
                root.SetActive(false);

                palm = CreatePrimitive("Palm", PrimitiveType.Sphere, root.transform, material).transform;
                palm.localScale = new Vector3(0.090f, 0.024f, 0.105f);

                for (int i = 0; i < BoneLayout.Length; i++)
                {
                    GameObject segment = CreatePrimitive(
                        "Finger Segment " + i,
                        PrimitiveType.Capsule,
                        root.transform,
                        material);
                    bones.Add(new BoneVisual(segment.transform, BoneLayout[i]));
                }
            }

            public bool Update(XRHand hand, Vector3 originPosition, Quaternion originRotation)
            {
                if (!hand.isTracked)
                {
                    SetVisible(false);
                    return false;
                }

                if (!TryGetWorldPose(hand, XRHandJointID.Palm, originPosition, originRotation, out Pose palmPose))
                {
                    SetVisible(false);
                    return false;
                }

                SetVisible(true);
                palm.position = palmPose.position;
                palm.rotation = palmPose.rotation;

                for (int i = 0; i < bones.Count; i++)
                {
                    BoneVisual bone = bones[i];
                    bool validA = TryGetWorldPose(hand, bone.Layout.Start, originPosition, originRotation, out Pose a);
                    bool validB = TryGetWorldPose(hand, bone.Layout.End, originPosition, originRotation, out Pose b);

                    if (validA && validB)
                        SetSegment(bone.Transform, a.position, b.position, bone.Layout.Radius);
                    else
                        bone.Transform.gameObject.SetActive(false);
                }

                return true;
            }

            public void SetVisible(bool visible)
            {
                if (root != null && root.activeSelf != visible)
                    root.SetActive(visible);
            }

            public void Dispose()
            {
                if (root != null)
                    Object.Destroy(root);
            }

            private static bool TryGetWorldPose(
                XRHand hand,
                XRHandJointID jointId,
                Vector3 originPosition,
                Quaternion originRotation,
                out Pose worldPose)
            {
                XRHandJoint joint = hand.GetJoint(jointId);
                if (joint.TryGetPose(out Pose localPose))
                {
                    worldPose = new Pose(
                        originPosition + originRotation * localPose.position,
                        originRotation * localPose.rotation);
                    return true;
                }

                worldPose = Pose.identity;
                return false;
            }
        }

        private sealed class ControllerHandVisual
        {
            private readonly GameObject root;
            private readonly Transform[] segments = new Transform[5];
            private readonly Transform palm;

            public ControllerHandVisual(string name, Material material, float thumbSide)
            {
                root = new GameObject(name);
                root.SetActive(false);

                palm = CreatePrimitive("Palm", PrimitiveType.Sphere, root.transform, material).transform;
                palm.localScale = new Vector3(0.075f, 0.027f, 0.090f);

                float[] fingerX = { -0.033f, -0.011f, 0.011f, 0.033f };
                float[] fingerLength = { 0.071f, 0.083f, 0.079f, 0.066f };

                for (int i = 0; i < 4; i++)
                {
                    GameObject finger = CreatePrimitive(
                        "Finger " + i,
                        PrimitiveType.Capsule,
                        root.transform,
                        material);
                    segments[i] = finger.transform;

                    Vector3 start = new Vector3(fingerX[i], 0.004f, 0.035f);
                    Vector3 end = new Vector3(fingerX[i] * 1.08f, 0.006f, 0.035f + fingerLength[i]);
                    SetLocalSegment(segments[i], start, end, 0.009f - i * 0.0004f);
                }

                GameObject thumb = CreatePrimitive("Thumb", PrimitiveType.Capsule, root.transform, material);
                segments[4] = thumb.transform;
                Vector3 thumbStart = new Vector3(thumbSide * 0.052f, -0.002f, 0.006f);
                Vector3 thumbEnd = new Vector3(thumbSide * 0.090f, 0.001f, 0.055f);
                SetLocalSegment(segments[4], thumbStart, thumbEnd, 0.012f);
            }

            public void SetPose(Vector3 position, Quaternion rotation)
            {
                root.transform.SetPositionAndRotation(position, rotation);
            }

            public void SetVisible(bool visible)
            {
                if (root != null && root.activeSelf != visible)
                    root.SetActive(visible);
            }

            public void Dispose()
            {
                if (root != null)
                    Object.Destroy(root);
            }

            private static void SetLocalSegment(Transform segment, Vector3 a, Vector3 b, float radius)
            {
                Vector3 delta = b - a;
                segment.localPosition = (a + b) * 0.5f;
                segment.localRotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
                segment.localScale = new Vector3(radius, delta.magnitude * 0.5f + radius, radius);
            }
        }

        private sealed class BoneVisual
        {
            public Transform Transform { get; }
            public JointBone Layout { get; }

            public BoneVisual(Transform transform, JointBone layout)
            {
                Transform = transform;
                Layout = layout;
            }
        }

        private struct JointBone
        {
            public XRHandJointID Start { get; }
            public XRHandJointID End { get; }
            public float Radius { get; }

            public JointBone(XRHandJointID start, XRHandJointID end, float radius)
            {
                Start = start;
                End = end;
                Radius = radius;
            }
        }

        private static GameObject CreatePrimitive(
            string name,
            PrimitiveType type,
            Transform parent,
            Material material)
        {
            GameObject primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, false);

            Collider collider = primitive.GetComponent<Collider>();
            if (collider != null)
                Object.Destroy(collider);

            Renderer renderer = primitive.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return primitive;
        }

        private static void SetSegment(Transform segment, Vector3 a, Vector3 b, float radius)
        {
            Vector3 delta = b - a;
            float length = delta.magnitude;
            if (length < 0.001f)
            {
                segment.gameObject.SetActive(false);
                return;
            }

            segment.gameObject.SetActive(true);
            segment.position = (a + b) * 0.5f;
            segment.rotation = Quaternion.FromToRotation(Vector3.up, delta / length);
            segment.localScale = new Vector3(radius, length * 0.5f + radius, radius);
        }
    }
}
