using System;
using TMPro;
using UnityEngine;

namespace GUI_Extensions
{
    public class HoldDurationHook : MonoBehaviour
    {
        public MouseButtons MouseButtons = MouseButtons.Left;
        public ButtonExtended DurationOrigin;
        public bool CountDown = true;
        public bool HideAtZero = false;
        public Color ColorTintAtReached = Color.white;
        [Range(0, 6)] public int DecimalPlaces = 1;
        public DecimalSeparator DecimalSeparator = DecimalSeparator.Auto;
        public bool Clamp = true;
        public string Prefix = "";
        public string Suffix = "";

        TextMeshProUGUI _text;
        bool _isTinted = false;

        private void Awake()
        {
            _text = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            if (DurationOrigin == null)
                Debug.LogWarning($"No Duration Origin in {gameObject.name}", gameObject);
        }

        string GetDurationText()
        {
            if (DurationOrigin == null) return "";

            float duration = 0;

            float leftDuration = DurationOrigin.LeftHoldDuration;
            float rightDuration = DurationOrigin.RightHoldDuration;
            float middleDuration = DurationOrigin.MiddleHoldDuration;

            if (MouseButtons.HasFlag(MouseButtons.Left) && MouseButtons.HasFlag(MouseButtons.Right) && MouseButtons.HasFlag(MouseButtons.Middle))
                duration = Mathf.Max(leftDuration, rightDuration, middleDuration);
            else if (MouseButtons.HasFlag(MouseButtons.Left) && MouseButtons.HasFlag(MouseButtons.Right))
                duration = Mathf.Max(leftDuration, rightDuration);
            else if (MouseButtons.HasFlag(MouseButtons.Left) && MouseButtons.HasFlag(MouseButtons.Middle))
                duration = Mathf.Max(leftDuration, middleDuration);
            else if (MouseButtons.HasFlag(MouseButtons.Right) && MouseButtons.HasFlag(MouseButtons.Middle))
                duration = Mathf.Max(rightDuration, middleDuration);
            else if (MouseButtons.HasFlag(MouseButtons.Left))
                duration = leftDuration;
            else if (MouseButtons.HasFlag(MouseButtons.Right))
                duration = rightDuration;
            else if (MouseButtons.HasFlag(MouseButtons.Middle))
                duration = middleDuration;
            else
                duration = 0;

            if (HideAtZero && duration == 0)
                return "";

            // Find Target Duration
            float maxDuration = 0;
            if (duration == DurationOrigin.LeftHoldDuration)
                maxDuration = GetMaxHoldDuration(DurationOrigin.LeftMouseButton);
            else if (duration == DurationOrigin.RightHoldDuration)
                maxDuration = GetMaxHoldDuration(DurationOrigin.RightMouseButton);
            else
                maxDuration = GetMaxHoldDuration(DurationOrigin.MiddleMouseButton);

            // Tint
            if (maxDuration <= duration)
                SetColorTint();
            else
                SetDefaultColor();

            // Reversed Counting
            if (CountDown)
            {
                if (Clamp)
                    duration = Mathf.Abs(maxDuration - Mathf.Clamp(duration, 0f, maxDuration));
                else
                    duration = Mathf.Abs(maxDuration - duration);
            }

            if (Clamp)
            {
                duration = Mathf.Clamp(duration, 0f, maxDuration);
            }

            string durationText = "";

            if (DecimalSeparator == DecimalSeparator.Auto)
                durationText = duration.ToString($"F{DecimalPlaces}", System.Globalization.CultureInfo.CurrentCulture);
            else if (DecimalSeparator == DecimalSeparator.Comma)
                durationText = duration.ToString($"F{DecimalPlaces}", System.Globalization.CultureInfo.InvariantCulture).Replace(".", ",");
            else
                durationText = duration.ToString($"F{DecimalPlaces}", System.Globalization.CultureInfo.InvariantCulture);

            return $"{Prefix}{durationText}{Suffix}";
        }

        float GetMaxHoldDuration(MouseClick click)
        {
            if (click.CustomHoldDuration == 0)
                return DurationOrigin.MasterScript.DefaultHoldDuration;
            else
                return click.CustomHoldDuration;
        }
        
        void SetColorTint()
        {
            if (_isTinted) return;
            _isTinted = true;
            _text.CrossFadeColor(
                    ColorTintAtReached,
                    0.1f,
                    true,
                    true);
        }
        void SetDefaultColor()
        {
            if (!_isTinted) return;
            _isTinted = false;
            _text.CrossFadeColor(
                    Color.white,
                    0.1f,
                    true,
                    true);
        }

        private void Update()
        {
            if (_text != null && DurationOrigin != null)
                _text.text = GetDurationText();
        }

        private void OnValidate()
        {
            _text = GetComponent<TextMeshProUGUI>();

            if (_text == null)
                Debug.LogWarning($"No TextMeshPro target for {nameof(HoldDurationHook)} in {name}",gameObject);
        }
    }
}
