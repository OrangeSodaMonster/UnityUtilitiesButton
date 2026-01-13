using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GUI_Extensions
{
    [System.Serializable]
    public class StatesColors
    {
        [ColorUsageAttribute(true, true)]
        public Color Normal = Color.white;
        [ColorUsageAttribute(true, true)]
        public Color Highlighted = new(0.9f, 0.9f, 0.9f);
        [ColorUsageAttribute(true, true)]
        public Color Pressed = new(0.7f, 0.7f, 0.7f);
        [ColorUsageAttribute(true, true)]
        public Color RightPressed = new(0.7f, 0.7f, 0.7f);
        [ColorUsageAttribute(true, true)]
        public Color MiddlePressed = new(0.7f, 0.7f, 0.7f);
        [ColorUsageAttribute(true, true)]
        public Color Selected = new(0.8f, 0.8f, 0.8f);
        [ColorUsageAttribute(true, true)]
        public Color Disabled = new(0.5f, 0.5f, 0.5f, 0.5f);
    }

    public class ColorTintByUiState : UiState
    {
        [Header("Transition")]
        [SerializeField] float fadeDuration = 0.1f;
        public float FadeDuration { get => fadeDuration; }
        [SerializeField] bool ignoreTimeScale = true;
        public bool IgnoreTimeScale { get => ignoreTimeScale; }
        [Space]
        public List<Graphic> Targets = new();
        [Space]
        [SerializeField] StatesColors colors;

        public void SetColors(StatesColors newColors)
        {
            colors = newColors;
        }
        public StatesColors GetColors() { return colors; }

        public void SetTransition(float newDuration, bool ignoreTimeScale)
        {
            fadeDuration = newDuration;
            this.ignoreTimeScale = ignoreTimeScale;
        }

        void OnValidate()
        {
            fadeDuration = Mathf.Max(0f, fadeDuration);
        }
        private void Reset()
        {
            Graphic graph = gameObject.GetComponent<Graphic>();
            if (graph != null)
            {
                Targets.Add(graph);
            }
        }

        public void SetTintState()
        {
            PossibleElementStates state = PickState();

            Color targetColor = state switch
            {
                PossibleElementStates.Normal => colors.Normal,
                PossibleElementStates.Highlighted => colors.Highlighted,
                PossibleElementStates.Pressed => colors.Pressed,
                PossibleElementStates.RightPressed => colors.RightPressed,
                PossibleElementStates.MiddlePressed => colors.MiddlePressed,
                PossibleElementStates.Selected => colors.Selected,
                PossibleElementStates.Disabled => colors.Disabled,
                _ => Color.white
            };

            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i] == null) continue;

                Targets[i].CrossFadeColor(
                    targetColor,
                    fadeDuration,
                    ignoreTimeScale,
                    true
                );
            }
        }

        protected override void OnNormal()
        {
            SetTintState();
        }
        protected override void OnHighlight()
        {
            SetTintState();
        }
        protected override void OnPress()
        {
            SetTintState();
        }
        protected override void OnRightPress()
        {
            SetTintState();
        }
        protected override void OnMiddlePress()
        {
            SetTintState();
        }
        protected override void OnSelected()
        {
            SetTintState();
        }
        protected override void OnDisabled()
        {
            SetTintState();
        }
    }
}