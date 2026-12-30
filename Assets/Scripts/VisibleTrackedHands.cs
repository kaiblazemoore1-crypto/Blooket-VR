using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace QuizRealmsVR
{
    public class VisibleTrackedHands : MonoBehaviour
    {
        private Transform leftHand;
        private Transform rightHand;
        private InputDevice leftDevice;
        private InputDevice rightDevice;

        private void Start()
        {
            leftHand = CreateHand("Left Visible Hand");
            rightHand = CreateHand("Right Visible Hand");
            var pointerObject = new GameObject("Right Controller Laser");
            pointerObject.transform.SetParent(transform, false);
            pointerObject.AddComponent<LineRenderer>();
            pointerObject.AddComponent<VrLaserPointer>();
        }

        private Transform CreateHand(string handName)
        {
            var root = new GameObject(handName).transform;
            root.SetParent(transform, false);
            AddPart(root, PrimitiveType.Sphere, new Vector3(0f, 0f, 0f), new Vector3(0.095f, 0.07f, 0.13f));
            AddPart(root, PrimitiveType.Capsule, new Vector3(0.065f, 0.005f, 0.005f), new Vector3(0.035f, 0.09f, 0.035f));
            AddPart(root, PrimitiveType.Capsule, new Vector3(0.025f, 0.02f, 0.075f), new Vector3(0.025f, 0.075f, 0.025f));
            AddPart(root, PrimitiveType.Capsule, new Vector3(-0.005f, 0.02f, 0.09f), new Vector3(0.025f, 0.08f, 0.025f));
            AddPart(root, PrimitiveType.Capsule, new Vector3(-0.035f, 0.015f, 0.075f), new Vector3(0.024f, 0.07f, 0.024f));
            AddPart(root, PrimitiveType.Capsule, new Vector3(-0.065f, 0.005f, 0.05f), new Vector3(0.022f, 0.06f, 0.022f));
            return root;
        }

        private void AddPart(Transform parent, PrimitiveType type, Vector3 localPosition, Vector3 localScale)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = "Hand Part";
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            var collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            var renderer = part.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = new Color(0.82f, 0.62f, 0.48f);
        }

        private void Update()
        {
            UpdateDevice(XRNode.LeftHand, ref leftDevice, leftHand);
            UpdateDevice(XRNode.RightHand, ref rightDevice, rightHand);
        }

        private void UpdateDevice(XRNode node, ref InputDevice device, Transform hand)
        {
            if (hand == null) return;
            if (!device.isValid)
            {
                var devices = new List<InputDevice>();
                InputDevices.GetDevicesAtXRNode(node, devices);
                if (devices.Count > 0) device = devices[0];
            }

            if (device.isValid &&
                device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position) &&
                device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation))
            {
                hand.SetPositionAndRotation(position, rotation);
                hand.gameObject.SetActive(true);
            }
            else
            {
                hand.gameObject.SetActive(false);
            }
        }
    }
}
