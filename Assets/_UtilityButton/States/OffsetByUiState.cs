using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GUI_Extensions
{
    [Serializable]
    public class StatesOffsets
    {
        public Vector2 Normal = Vector2.zero;
        public Vector2 Highlighted = new Vector2(0, 10f);
        public Vector2 Pressed = new Vector2(0, 15f);
        public Vector2 RightPressed = new Vector2(0, 15f);
        public Vector2 MiddlePressed = new Vector2(0, 15f);
        public Vector2 Selected = new Vector2(0, 5f);
        public Vector2 Disabled = Vector2.zero;
    }

    public class OffsetByUiState : UiState
    {
        [Header("Transition")]
        [SerializeField] float offsetDuration = 0.1f;
        public float OffsetDuration { get => offsetDuration; }
        [SerializeField] bool ignoreTimeScale = true;
        public bool IgnoreTimeScale { get => ignoreTimeScale; }
        [Space]
        public List<RectTransform> Targets = new();
        [Space]
        [SerializeField] StatesOffsets offsets;

        List<Vector2> _targetOriginalPosition = new();
        Dictionary<RectTransform, Coroutine> _runningRoutines = new();

        public void SetOffsets (StatesOffsets newOffsets)
        {
            offsets = newOffsets;
        }
        public StatesOffsets GetOffsets() { return offsets; }

        public void SetTransition(float newDuration, bool ignoreTimeScale)
        {
            offsetDuration = newDuration;
            this.ignoreTimeScale = ignoreTimeScale;
        }

        void OnValidate()
        {
            offsetDuration = Mathf.Max(0f, offsetDuration);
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
                _targetOriginalPosition.Add(Targets[i].localPosition);
            }
        }

        protected override void OnNormal()
        {
            Offset(offsets.Normal);
        }

        protected override void OnHighlight()
        {
            Offset(offsets.Highlighted);
        }

        protected override void OnPress()
        {
            Offset(offsets.Pressed);
        }

        protected override void OnRightPress()
        {
            Offset(offsets.RightPressed);
        }

        protected override void OnMiddlePress()
        {
            Offset(offsets.MiddlePressed);
        }

        protected override void OnSelected()
        {
            Offset(offsets.Selected);
        }

        protected override void OnDisabled()
        {
            Offset(offsets.Disabled);
        }

        void Offset(Vector2 offset)
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i] == null) continue;

                if (offsetDuration == 0)
                    Targets[i].localPosition = _targetOriginalPosition[i] + offset;
                else
                {
                    if (_runningRoutines.TryGetValue(Targets[i], out Coroutine c))
                        StopCoroutine(c);

                    _runningRoutines[Targets[i]] = StartCoroutine(OffsetRoutine(Targets[i], _targetOriginalPosition[i] + offset));
                }
            }

            IEnumerator OffsetRoutine(RectTransform rect, Vector2 newPosition)
            {
                Vector3 from = rect.localPosition;
                float t = 0f;

                while (t <= offsetDuration)
                {
                    if (ignoreTimeScale)
                        t += Time.unscaledDeltaTime / offsetDuration;
                    else
                        t += Time.deltaTime / offsetDuration;

                    rect.localPosition = Vector3.Lerp(from, newPosition, t);
                    yield return null;
                }

                rect.localPosition = newPosition;
            }
        }
    }
}