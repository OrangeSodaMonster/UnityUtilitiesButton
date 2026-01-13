using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

namespace GUI_Extensions
{
    [Serializable]
    public class StatesAnimationTriggers
    {
        public string Normal = "Normal";
        public string Highlighted = "Highlighted";
        public string Pressed = "Pressed";
        public string RightPressed = "RightPressed";
        public string MiddlePressed = "MiddlePressed";
        public string Selected = "Selected";
        public string Disabled = "Disabled";
    }

    public class AnimationByUiState : UiState
    {
        [Header("Controller")]
        [SerializeField] AnimatorController controller;
        public AnimatorController Controller { get => controller; }

        [Space]
        [SerializeField] List<GameObject> targets = new();

        [Space]
        [SerializeField] StatesAnimationTriggers triggers;
        public StatesAnimationTriggers Trigger { get => triggers; }

        List<Animator> _targetAnimators = new List<Animator>();

        // for inspector use
        [HideInInspector] public bool HideSetAnimatorsButton = false;
        [HideInInspector] public bool HideGenerateControllerButton = false;

        public void ChangeTargets(List<GameObject> newTargets)
        {
            targets.Clear();
            targets = new(newTargets);
            _targetAnimators.Clear();
            AddAnimatorAndControllerToAllTargets();

            for (int i = 0; i < targets.Count; i++)
            {
                _targetAnimators.Add(targets[i].GetComponent<Animator>());
            }
        }
        public List<GameObject> GetTargets() { return targets; }

        public void ChangeController(AnimatorController newController, StatesAnimationTriggers newTriggers)
        {
            controller = newController;
            triggers = newTriggers;

            AddAnimatorAndControllerToAllTargets();
        }

        protected override void Start()
        {
            base.Start();

            for (int i = 0; i < targets.Count; i++)
            {
                _targetAnimators.Add(targets[i].GetComponent<Animator>());
            }
        }

        public void AddAnimatorAndControllerToAllTargets()
        {
            for (int i = 0; i < targets.Count; i++)
            {
                Animator animator = targets[i].GetComponent<Animator>();

                if (animator == null)
                {
                    animator = targets[i].AddComponent<Animator>();
                }

                animator.runtimeAnimatorController = controller;
            }

            HideSetAnimatorsButton = true;
        }

        bool CheckIfTriggersHaveNames()
        {
            if (triggers == null) return false;

            bool haveName = true;

            if (triggers.Normal == "" || triggers.Normal == null) haveName = false;
            if (triggers.Highlighted == "" || triggers.Highlighted == null) haveName = false;
            if (triggers.Pressed == "" || triggers.Pressed == null) haveName = false;
            if (triggers.Selected == "" || triggers.Selected == null) haveName = false;
            if (triggers.Disabled == "" || triggers.Disabled == null) haveName = false;

            if ((triggers.RightPressed == "" || triggers.RightPressed == null) && DifferentiateMouseButtons)
                haveName = false;
            else if ((triggers.RightPressed == "" || triggers.RightPressed == null) && !DifferentiateMouseButtons)
                triggers.RightPressed = "RightPressed";

            if ((triggers.MiddlePressed == "" || triggers.MiddlePressed == null) && DifferentiateMouseButtons)
                haveName = false;
            else if ((triggers.MiddlePressed == "" || triggers.MiddlePressed == null) && !DifferentiateMouseButtons)
                triggers.MiddlePressed = "MiddlePressed";

            return haveName;
        }
        
        public void CreateAnimationController()
        {
            controller = GenerateAnimatorController.CreateAnimatorControllerOSM(triggers);

            HideGenerateControllerButton = true;
            HideSetAnimatorsButton = false;
        }

        bool CheckIfAllAnimatorsAndControllersAreSet()
        {
            bool areSet = true;

            for (int i = 0; i < targets.Count; i++)
            {
                Animator animator = targets[i].GetComponent<Animator>();

                if (animator == null)
                    areSet = false;
                else if (animator.runtimeAnimatorController != controller && controller != null)
                    areSet = false;
            }

            if (controller == null)
                areSet = true;
            if (targets.Count == 0)
                areSet = true;

            return areSet;
        }

        private void OnValidate()
        {
            // So the buttons appear after adding the component
            EditorApplication.delayCall -= CheckButtonFlags;
            EditorApplication.delayCall += CheckButtonFlags;

            void CheckButtonFlags()
            {
                HideGenerateControllerButton = !CheckIfTriggersHaveNames() || controller != null;
                HideSetAnimatorsButton = CheckIfAllAnimatorsAndControllersAreSet();
            }
        }
        private void Reset()
        {
            targets.Add(gameObject);

            HideGenerateControllerButton = false;
            HideSetAnimatorsButton = true;
        }

        protected override void OnNormal()
        {
            SetAnimatorTriggers(triggers.Normal);
        }
        protected override void OnHighlight()
        {
            SetAnimatorTriggers(triggers.Highlighted);
        }
        protected override void OnPress()
        {
            SetAnimatorTriggers(triggers.Pressed);
        }
        protected override void OnRightPress()
        {
            SetAnimatorTriggers(triggers.RightPressed);
        }
        protected override void OnMiddlePress()
        {
            SetAnimatorTriggers(triggers.MiddlePressed);
        }
        protected override void OnSelected()
        {
            SetAnimatorTriggers(triggers.Selected);
        }
        protected override void OnDisabled()
        {
            SetAnimatorTriggers(triggers.Disabled);
        }

        void SetAnimatorTriggers(string trueParameterName)
        {
            for (int i = 0; i < _targetAnimators.Count; i++)
            {
                if(_targetAnimators[i] == null) continue;
                _targetAnimators[i].SetTrigger("Is"+trueParameterName);
            }
        }
    }
}