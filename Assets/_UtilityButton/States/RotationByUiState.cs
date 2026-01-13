using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GUI_Extensions
{
    [Serializable]
    public class StatesRotations
    {
        public Vector3 Normal = Vector3.zero;
        public Vector3 Highlighted = new(0, 0, 10);
        public Vector3 Pressed = new(0, 0, 15);
        public Vector3 RightPressed = new(0, 0, 15);
        public Vector3 MiddlePressed = new(0, 0, 15);
        public Vector3 Selected = new(0, 0, 5);
        public Vector3 Disabled = Vector3.zero;
    }

    public class RotationByUiState : UiState
    {
        [Header("Transition")]
        [SerializeField] float rotateDuration = 0.1f;
        public float RotateDuration { get => rotateDuration; }
        [SerializeField] bool ignoreTimeScale = true;
        public bool IgnoreTimeScale { get => ignoreTimeScale; }

        [Space]
        public List<RectTransform> Targets = new();

        [Space]
        [SerializeField] StatesRotations rotations;

        List<Quaternion> _targetOriginalRotation = new();
        Dictionary<RectTransform, Coroutine> _runningRoutines = new();

        public void SetRotations(StatesRotations newRotations)
        {
            rotations = newRotations;
        }
        public StatesRotations GetRotations() {  return rotations; }

        public void SetTransition(float newDuration, bool ignoreTimeScale)
        {
            rotateDuration = newDuration;
            this.ignoreTimeScale = ignoreTimeScale;
        }

        void OnValidate()
        {
            rotateDuration = Mathf.Max(0f, rotateDuration);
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
                _targetOriginalRotation.Add(Targets[i].localRotation);
            }
        }

        protected override void OnNormal()
        {
            Rotate(rotations.Normal);
        }

        protected override void OnHighlight()
        {
            Rotate(rotations.Highlighted);
        }

        protected override void OnPress()
        {
            Rotate(rotations.Pressed);
        }

        protected override void OnRightPress()
        {
            Rotate(rotations.RightPressed);
        }

        protected override void OnMiddlePress()
        {
            Rotate(rotations.MiddlePressed);
        }

        protected override void OnSelected()
        {
            Rotate(rotations.Selected);
        }

        protected override void OnDisabled()
        {
            Rotate(rotations.Disabled);
        }

        void Rotate(Vector3 eulerRotation)
        {
            Quaternion rotation = Quaternion.Euler(eulerRotation);

            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i] == null) continue;

                if (rotateDuration == 0)
                    Targets[i].localRotation = _targetOriginalRotation[i] * rotation;
                else
                {
                    if (_runningRoutines.TryGetValue(Targets[i], out Coroutine c))
                        StopCoroutine(c);

                    _runningRoutines[Targets[i]] = StartCoroutine(OffsetRoutine(Targets[i], _targetOriginalRotation[i] * rotation));
                }
            }

            IEnumerator OffsetRoutine(RectTransform rect, Quaternion newRotation)
            {
                Quaternion from = rect.localRotation;
                float t = 0f;

                while (t <= rotateDuration)
                {
                    if (ignoreTimeScale)
                        t += Time.unscaledDeltaTime / rotateDuration;
                    else
                        t += Time.deltaTime / rotateDuration;

                    rect.localRotation = Quaternion.Slerp(from, newRotation, t);
                    yield return null;
                }

                rect.localRotation = newRotation;
            }
        }
    }
}