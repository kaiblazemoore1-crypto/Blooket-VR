using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;

namespace QuizRealmsVR
{
    [RequireComponent(typeof(LineRenderer))]
    public class VrLaserPointer : MonoBehaviour
    {
        [SerializeField] private float laserLength = 8f;
        private LineRenderer line;
        private InputDevice rightController;
        private bool triggerWasPressed;
        private readonly List<RaycastResult> hits = new List<RaycastResult>();
        private PointerEventData pointerData;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.008f;
            line.endWidth = 0.003f;
            line.useWorldSpace = true;
        }

        private void Update()
        {
            if (!rightController.isValid || !rightController.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position))
            {
                var devices = new List<InputDevice>();
                InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
                if (devices.Count > 0) rightController = devices[0];
                line.enabled = false;
                return;
            }

            rightController.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation);
            Vector3 origin = position;
            Vector3 direction = rotation * Vector3.forward;
            line.enabled = true;
            line.SetPosition(0, origin);
            line.SetPosition(1, origin + direction * laserLength);

            Camera cam = Camera.main;
            Canvas canvas = FindObjectOfType<Canvas>();
            if (cam == null || canvas == null || EventSystem.current == null)
            {
                triggerWasPressed = ReadTrigger();
                return;
            }

            Plane menuPlane = new Plane(canvas.transform.forward, canvas.transform.position);
            Ray ray = new Ray(origin, direction);
            if (menuPlane.Raycast(ray, out float distance) && distance > 0f)
            {
                Vector3 worldPoint = ray.GetPoint(distance);
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPoint);
                pointerData = new PointerEventData(EventSystem.current) { position = screenPoint };
                hits.Clear();
                canvas.GetComponent<GraphicRaycaster>().Raycast(pointerData, hits);

                if (hits.Count > 0)
                {
                    line.SetPosition(1, worldPoint);
                    if (ReadTrigger() && !triggerWasPressed)
                        Activate(hits[0].gameObject);
                }
            }

            triggerWasPressed = ReadTrigger();
        }

        private bool ReadTrigger()
        {
            return rightController.isValid &&
                   rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed) && pressed;
        }

        private static void Activate(GameObject target)
        {
            Button button = target.GetComponentInParent<Button>();
            if (button != null && button.interactable)
            {
                button.onClick.Invoke();
                return;
            }

            InputField input = target.GetComponentInParent<InputField>();
            if (input != null)
                input.ActivateInputField();
        }
    }
}
