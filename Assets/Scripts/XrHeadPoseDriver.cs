using UnityEngine;
using UnityEngine.XR;

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Applies the active OpenXR HMD pose to the Main Camera relative to its
    /// tracking-origin parent. This avoids a static desktop camera in the Quest
    /// player while keeping the prototype self-contained.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class XrHeadPoseDriver : MonoBehaviour
    {
        private Vector3 editorFallbackPosition;
        private Quaternion editorFallbackRotation;

        private void Awake()
        {
            editorFallbackPosition = transform.localPosition;
            editorFallbackRotation = transform.localRotation;
        }

        private void LateUpdate()
        {
            InputDevice head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (!head.isValid)
                return;

            if (head.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position) &&
                head.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation))
            {
                transform.localPosition = position;
                transform.localRotation = rotation;
            }
            else
            {
                // Keep the last valid pose during short tracking interruptions.
                // Do not snap the player's view to an arbitrary world transform.
            }
        }
    }
}
