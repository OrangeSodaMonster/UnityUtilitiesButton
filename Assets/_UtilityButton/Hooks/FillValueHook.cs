using UnityEngine;
using UnityEngine.UI;

namespace GUI_Extensions
{
    public class FillValueHook : MonoBehaviour
    {
        public MouseButtons MouseButtons = MouseButtons.Left;
        public ButtonExtended ValueOrigin;
        public bool Reverse = false;

        Slider _slider;
        Image _image;

        private void Awake()
        {
            _slider = GetComponentInChildren<Slider>();
            _image = GetComponentInChildren<Image>();
        }

        private void Start()
        {
            if (ValueOrigin == null)
                Debug.LogWarning($"No Value Origin in {gameObject.name}",gameObject);
        }

        float GetValue()
        {
            if (ValueOrigin == null) return 0;

            float value = 0;

            float leftValue = ValueOrigin.LeftHoldValue;
            float rightValue = ValueOrigin.RightHoldValue;
            float middleValue = ValueOrigin.MiddleHoldValue;

            if (MouseButtons.HasFlag(MouseButtons.Left) && MouseButtons.HasFlag(MouseButtons.Right) && MouseButtons.HasFlag(MouseButtons.Middle))
                value = Mathf.Max(leftValue, rightValue, middleValue);
            else if (MouseButtons.HasFlag(MouseButtons.Left) && MouseButtons.HasFlag(MouseButtons.Right))
                value = Mathf.Max(leftValue, rightValue);
            else if (MouseButtons.HasFlag(MouseButtons.Left) && MouseButtons.HasFlag(MouseButtons.Middle))
                value = Mathf.Max(leftValue, middleValue);
            else if (MouseButtons.HasFlag(MouseButtons.Right) && MouseButtons.HasFlag(MouseButtons.Middle))
                value = Mathf.Max(rightValue, middleValue);
            else if (MouseButtons.HasFlag(MouseButtons.Left))
                value = leftValue;
            else if (MouseButtons.HasFlag(MouseButtons.Right))
                value = rightValue;
            else if (MouseButtons.HasFlag(MouseButtons.Middle))
                value = middleValue;
            else
                value = 0;

            value = Mathf.Clamp(value, 0f, 1f);
            if (!Reverse)
                return value;
            else
                return Mathf.Abs(1f-value);
        }

        private void Update()
        {
            if (_slider != null)
                _slider.value = GetValue();

            if (_image != null && _image.type == Image.Type.Filled)
                _image.fillAmount = GetValue();
        }

        private void OnValidate()
        {
            _slider = GetComponentInChildren<Slider>();
            _image = GetComponentInChildren<Image>();

            if (_slider == null && (_image == null || _image.type != Image.Type.Filled))
                Debug.LogWarning($"No target Slider or Image Fill for {nameof(FillValueHook)} in {name}",gameObject);
        }
    }
}
