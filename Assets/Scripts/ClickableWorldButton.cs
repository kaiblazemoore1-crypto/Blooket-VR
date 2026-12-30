using System;
using UnityEngine;

namespace BlooketVRUnofficial
{
    [RequireComponent(typeof(Collider))]
    public class ClickableWorldButton : MonoBehaviour
    {
        private Action onPressed;
        private bool isReady;

        public void Initialize(Action callback)
        {
            onPressed = callback;
            isReady = true;
        }

        public void Press()
        {
            if (isReady && onPressed != null)
                onPressed();
        }
    }
}
