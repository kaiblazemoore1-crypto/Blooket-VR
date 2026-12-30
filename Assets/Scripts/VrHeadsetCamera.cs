using UnityEngine;
using UnityEngine.XR;

namespace QuizRealmsVR
{
    [RequireComponent(typeof(Camera))]
    public class VrHeadsetCamera : MonoBehaviour
    {
        private void LateUpdate()
        {
            if (!XRSettings.isDeviceActive) return;

#pragma warning disable 618
            transform.localPosition = InputTracking.GetLocalPosition(XRNode.Head);
            transform.localRotation = InputTracking.GetLocalRotation(XRNode.Head);
#pragma warning restore 618
        }
    }
}
