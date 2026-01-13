using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GUI_Extensions
{
    [Serializable]
    public class StatesScales
    {
        public Vector2 Normal = Vector2.one;
        public Vector2 Highlighted = new Vector2(1.1f, 1.1f);
        public Vector2 Pressed = new Vector2(1.15f, 1.15f);
        public Vector2 RightPressed = new Vector2(1.15f, 1.15f);
        public Vector2 MiddlePressed = new Vector2(1.15f, 1.15f);
        public Vector2 Selected = new Vector2(1.05f, 1.05f);
        public Vector2 Disabled = Vector2.one;
    }

    public class ScaleByUiState : UiState
    {
        [Header("Transition")]
        [SerializeField] float scaleDuration = 0.1f;
        public float ScaleDuration { get => scaleDuration; }
        [SerializeField] bool ignoreTimeScale = true;
        public bool IgnoreTimeScale { get => ignoreTimeScale; }
        [Space]
        public List<RectTransform> Targets = new();
        [Space]
        [SerializeField] StatesScales scales;

        List<Vector2> _targetOriginalScales = new();
        Dictionary<RectTransform, Coroutine> _runningRoutines = new();

        public void SetScales(StatesScales newScales)
        {
            scales = newScales;
        }
        public StatesScales GetScales() { return scales; }

        public void SetTransition(float newDuration, bool ignoreTimeScale)
        {
            scaleDuration = newDuration;
            this.ignoreTimeScale = ignoreTimeScale;
        }

        void OnValidate()
        {
            scaleDuration = Mathf.Max(0f, scaleDuration);
        }
        private void Reset()
        {
            RectTransform rect = gameObject.GetComponent<RectTransform>();
            if (rect != null)
            {
                Targets.Add(rect);
            }
        }

        protected override void Start()
        {
            base.Start();

            for (int i = 0; i < Targets.Count; i++)
            {
                _targetOriginalScales.Add(Targets[i].localScale);
            }
        }

        protected override void OnNormal()
        {
            ChangeScale(scales.Normal);
        }

        protected override void OnHighlight()
        {
            ChangeScale(scales.Highlighted);
        }

        protected override void OnPress()
        {
            ChangeScale(scales.Pressed);
        }

        protected override void OnRightPress()
        {
            ChangeScale(scales.RightPressed);
        }

        protected override void OnMiddlePress()
        {
            ChangeScale(scales.MiddlePressed);
        }

        protected override void OnSelected()
        {
            ChangeScale(scales.Selected);
        }

        protected override void OnDisabled()
        {
            ChangeScale(scales.Disabled);
        }

        void ChangeScale(Vector2 scale)
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i] == null) continue;

                if (scaleDuration == 0)
                    Targets[i].localScale = Vector2.Scale(_targetOriginalScales[i], scale);
                else
                {
                    if (_runningRoutines.TryGetValue(Targets[i], out Coroutine c))
                        StopCoroutine(c);

                    _runningRoutines[Targets[i]] = StartCoroutine(ScaleRoutine(Targets[i], Vector2.Scale(_targetOriginalScales[i], scale)));
                }
            }

            IEnumerator ScaleRoutine(RectTransform rect, Vector2 newScale)
            {
                Vector3 from = rect.localScale;
                float t = 0f;

                while (t <= scaleDuration)
                {
                    if (ignoreTimeScale)
                        t += Time.unscaledDeltaTime / scaleDuration;
                    else
                        t += Time.deltaTime / scaleDuration;

                    rect.localScale = Vector3.Lerp(from, newScale, t);
                    yield return null;
                }

                rect.localScale = newScale;
            }
        }        
    }
}