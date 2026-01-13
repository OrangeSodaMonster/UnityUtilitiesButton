using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GUI_Extensions
{
    [RequireComponent(typeof(GUI_Extensions_Selectable))]
    [DisallowMultipleComponent]
    public class ButtonExtended : GUI_Extensions_PointerState
    {
        [SerializeField] MouseButtons clickOrigins = MouseButtons.Left;
        [HideInInspector] MouseButtons ClickOrigins => clickOrigins;

        //Public Events
        [Tooltip("If true, the first click will only select the object without calling any event")]
        public bool FirstClickSelects = false;
        public MouseClick LeftMouseButton = new();

        public bool RightClickSelects = false;
        [Tooltip("If true, the first click will only select the object without calling any event")]
        public bool FirstRightClickSelects = false;
        public MouseClick RightMouseButton = new();

        public bool MiddleClickSelects = false;
        [Tooltip("If true, the first click will only select the object without calling any event")]
        public bool FirstMiddleClickSelects = false;
        public MouseClick MiddleMouseButton = new();

        //References and Variables
        GUI_Extensions_Master _masterScript;
        public GUI_Extensions_Master MasterScript { get => _masterScript; }

        // Click States
        ClickState _leftClick = new();
        ClickState _rightClick = new();
        ClickState _middleClick = new();

        //Hold values
        float _leftHoldValue;
        public float LeftHoldValue { get => _leftHoldValue; }
        float _rightHoldValue;
        public float RightHoldValue { get => _rightHoldValue; }
        float _middleHoldValue;
        public float MiddleHoldValue { get => _middleHoldValue; }

        //Hold durations
        float _leftHoldDuration;
        public float LeftHoldDuration { get => _leftHoldDuration; }
        float _rightHoldDuration;
        public float RightHoldDuration { get => _rightHoldDuration; }
        float _middleHoldDuration;
        public float MiddleHoldDuration { get => _middleHoldDuration; }

        //ModKeys in use
        [HideInInspector] public List<ModKeys> ModKeysInUse_Left = new();
        [HideInInspector] public List<ModKeys> ModKeysInUse_Right = new();
        [HideInInspector] public List<ModKeys> ModKeysInUse_Middle = new();

        //Hold duration Events
        [HideInInspector] public UnityEvent OnLeftHoldDurationReached = new();
        [HideInInspector] public UnityEvent OnRightHoldDurationReached = new();
        [HideInInspector] public UnityEvent OnMiddleHoldDurationReached = new();

        // Internal only
        [NonSerialized] bool _justSelected = false;

        protected override void Start()
        {
            base.Start();

            OnRightPressed.AddListener(HandleRightClickSelect);
            OnMiddlePressed.AddListener(HandleMiddleClickSelect);


            LeftMouseButton.Button = MouseButton.Left;
            RightMouseButton.Button = MouseButton.Right;
            MiddleMouseButton.Button = MouseButton.Middle;

            OnLeftReleased.AddListener(LeftHoldReset);
            OnRightReleased.AddListener(RightHoldReset);
            OnMiddleReleased.AddListener(MiddleHoldReset);            
        }       


        // Reset hold values on pointer up
        void LeftHoldReset()
        {
            StartCoroutine(HoldResetRoutine());

            IEnumerator HoldResetRoutine()
            {
                yield return null;

                _leftClick.PointerDownHoldingTime = 0;
                _leftHoldValue = 0;
                _leftHoldDuration = 0;
            }
        }
        void RightHoldReset()
        {
            StartCoroutine(HoldResetRoutine());

            IEnumerator HoldResetRoutine()
            {
                yield return null;

                _rightClick.PointerDownHoldingTime = 0;
                _rightHoldValue = 0;
                _rightHoldDuration = 0;
            }
        }
        void MiddleHoldReset()
        {
            StartCoroutine(HoldResetRoutine());

            IEnumerator HoldResetRoutine()
            {
                yield return null;

                _middleClick.PointerDownHoldingTime = 0;
                _middleHoldValue = 0;
                _middleHoldDuration = 0;
            }
        }

        void HandleRightClickSelect()
        {
            if (RightClickSelects)
                EventSystem.current.SetSelectedGameObject(gameObject);
        }

        void HandleMiddleClickSelect()
        {
            if (MiddleClickSelects)
                EventSystem.current.SetSelectedGameObject(gameObject);
        }

        

        void SetClickStates()
        {
            _leftClick.IsPointerDown = _states.IsLeftPressed;
            _leftClick.IsPointerDownThisFrame = _states.WasLeftPressedThisFrame;
            _leftClick.IsPointerUpThisFrame = _states.WasLeftReleasedThisFrame;

            _rightClick.IsPointerDown = _states.IsRightPressed;
            _rightClick.IsPointerDownThisFrame = _states.WasRightPressedThisFrame;
            _rightClick.IsPointerUpThisFrame = _states.WasRightReleasedThisFrame;

            _middleClick.IsPointerDown = _states.IsMiddlePressed;
            _middleClick.IsPointerDownThisFrame = _states.WasMiddlePressedThisFrame;
            _middleClick.IsPointerUpThisFrame = _states.WasMiddleReleasedThisFrame;
        }

        protected override void Update()
        {
            base.Update();

            SetClickStates();
            CheckHoldDurationsReached();

            if (Selectable != null)
                Selectable.interactable = Selectable.interactable;

            if (clickOrigins.HasFlag(MouseButtons.Left))
                HandleClick(
                _leftClick, LeftMouseButton,
                ModKeysInUse_Left,
                ref _leftHoldValue, ref _leftHoldDuration
                );

            if (clickOrigins.HasFlag(MouseButtons.Right))
                HandleClick(
                _rightClick, RightMouseButton,
                ModKeysInUse_Right,
                ref _rightHoldValue, ref _rightHoldDuration
                );

            if (clickOrigins.HasFlag(MouseButtons.Middle))
                HandleClick(
                _middleClick, MiddleMouseButton,
                ModKeysInUse_Middle,
                ref _middleHoldValue, ref _middleHoldDuration
            );
        }

        void HandleClick(
        ClickState clickState,
        MouseClick mouseClick,
        List<ModKeys> modKeysInUse,
        ref float holdValue,
        ref float holdDuration)
        {
            if (!Selectable.interactable) return;

            bool onButtonDown = mouseClick.OnButtonDown;
            if (mouseClick.ClickTypes.HasFlag(ClickTypes.HoldClick))
                onButtonDown = false;

            float doubleClickInterval = 0;
            float targetHoldDuration = 0;

            if (_masterScript != null && mouseClick.CustomDoubleClickInterval <= 0)
                doubleClickInterval = _masterScript.DefaultDoubleClickInterval;
            else if (mouseClick.CustomDoubleClickInterval <= 0)
                doubleClickInterval = 0.35f;
            else
                doubleClickInterval = mouseClick.CustomDoubleClickInterval;

            if (_masterScript != null && mouseClick.CustomHoldDuration <= 0)
                targetHoldDuration = _masterScript.DefaultHoldDuration;
            else if (mouseClick.CustomHoldDuration <= 0)
                targetHoldDuration = 0.8f;
            else
                targetHoldDuration = mouseClick.CustomHoldDuration;
            
            if((mouseClick.Button == MouseButton.Left && FirstClickSelects ||
                mouseClick.Button == MouseButton.Right && FirstRightClickSelects ||
                mouseClick.Button == MouseButton.Middle && FirstMiddleClickSelects)
                && _states.WasSelectedThisFrame)
            {
                _justSelected = true;
            }

            // button Down
            if (clickState.IsPointerDownThisFrame && !_justSelected && onButtonDown)
            {
                clickState.WasClicked = true;

                if (mouseClick.ClickTypes.HasFlag(ClickTypes.DoubleClick) &&
                    clickState.CalledClick && clickState.TimeSinceWasClicked <= doubleClickInterval && !CheckModKeysInUse())
                {
                    ResetClick(clickState);
                    mouseClick.OnDoubleClick.Invoke();
                    CallDoubleClickEventOnMaster();
                }
                else
                {
                    clickState.CalledClick = true;
                }

                clickState.PointerDownHoldingTime = 0;
            }
            else if (clickState.IsPointerDownThisFrame)
            {
                _justSelected = false;
            }

            // button up
            if (clickState.IsPointerUpThisFrame && !_justSelected && !onButtonDown)
            {
                clickState.WasClicked = true;

                if (mouseClick.ClickTypes.HasFlag(ClickTypes.HoldClick) &&
                    clickState.PointerDownHoldingTime >= targetHoldDuration && !CheckModKeysInUse())
                {
                    mouseClick.OnHoldClick.Invoke();

                    if(mouseClick.CallHoldOnMaster != MasterEventCategory.None)
                        CallHoldEventOnMaster();
                }
                else if (mouseClick.ClickTypes.HasFlag(ClickTypes.DoubleClick) &&
                    clickState.CalledClick && clickState.TimeSinceWasClicked <= doubleClickInterval && !CheckModKeysInUse())
                {
                    ResetClick(clickState);
                    mouseClick.OnDoubleClick.Invoke();
                    if (mouseClick.CallDoubleClickOnMaster != MasterEventCategory.None)
                        CallDoubleClickEventOnMaster();
                }
                else
                {
                    clickState.CalledClick = true;
                }

                clickState.PointerDownHoldingTime = 0;
            }
            else if (clickState.IsPointerUpThisFrame)
            {
                _justSelected = false;
            }

            // deal with double/simple click events
            if (clickState.CalledClick)
            {
                if (!mouseClick.ClickTypes.HasFlag(ClickTypes.DoubleClick))
                    InvokeSingleClick(clickState, mouseClick.OnClick);
                else
                    clickState.CalledClickTimer += Time.unscaledDeltaTime;

                if (clickState.CalledClickTimer >= doubleClickInterval)
                {
                    InvokeSingleClick(clickState, mouseClick.OnClick);
                }
            }            

            // Dbl click timer
            if (clickState.WasClicked && !_justSelected)
                clickState.TimeSinceWasClicked += Time.unscaledDeltaTime;
            // Hold Timer
            if (clickState.IsPointerDown && !_justSelected)
                clickState.PointerDownHoldingTime += Time.unscaledDeltaTime;
            //Reset double click timer
            if (clickState.TimeSinceWasClicked > doubleClickInterval)
            {
                ResetClick(clickState);
            }

            // Reset frame pointer flags
            clickState.IsPointerUpThisFrame = false;
            clickState.IsPointerDownThisFrame = false;

            // Set hold duration and value for hooks
            if (mouseClick.ClickTypes.HasFlag(ClickTypes.HoldClick) && clickState.IsPointerDown)
            {
                holdValue = clickState.PointerDownHoldingTime/targetHoldDuration;
                holdDuration = clickState.PointerDownHoldingTime;
            }
            else
            {
                holdValue = 0;
                holdDuration = 0;
            }

            void CallHoldEventOnMaster()
            {
                if (_masterScript == null)
                {
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
                    return;
                }
                if (mouseClick.CallHoldOnMaster != MasterEventCategory.None)
                    _masterScript.CallEvent(mouseClick.Button, ClickType.HoldClick, mouseClick.CallHoldOnMaster);
            }

            void CallDoubleClickEventOnMaster()
            {
                if (_masterScript == null)
                {
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
                    return;
                }
                if (mouseClick.CallDoubleClickOnMaster != MasterEventCategory.None)
                    _masterScript.CallEvent(mouseClick.Button, ClickType.DoubleClick, mouseClick.CallHoldOnMaster);
            }

            void CallClickEventOnMaster()
            {
                if(_masterScript == null)
                {
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
                    return;
                }
                if (mouseClick.CallClickOnMaster != MasterEventCategory.None)
                    _masterScript.CallEvent(mouseClick.Button, ClickType.SingleClick, mouseClick.CallHoldOnMaster);
            }

            void InvokeSingleClick(ClickState state, UnityEvent OnSingle)
            {
                state.CalledClick = false;
                state.CalledClickTimer = 0;                               

                if (mouseClick.ClickTypes.HasFlag(ClickTypes.SingleClick) && !CheckModKeysInUse())
                    OnSingle.Invoke();

                if (!CheckModKeysInUse() && mouseClick.CallClickOnMaster != MasterEventCategory.None)
                    CallClickEventOnMaster();
            }        
            
            bool CheckModKeysInUse()
            {
                bool keysInUse = false;
                for (int i = 0; i < modKeysInUse.Count; i++)
                {
                    if (ModKeysEvent.CheckModKeyCombination(modKeysInUse[i]))
                        keysInUse = true;
                }

                return keysInUse;
            }
        }

        void ResetClick(ClickState state)
        {
            state.WasClicked = false;
            state.TimeSinceWasClicked = 0;
            state.CalledClick = false;
            state.CalledClickTimer = 0;
        }

        bool _calledLeftHold = false;
        bool _calledRightHold = false;
        bool _calledMiddleHold = false;

        void CheckHoldDurationsReached()
        {
            if(_leftHoldValue >= 1 && !_calledLeftHold)
            {
                OnLeftHoldDurationReached.Invoke();
                _calledLeftHold = true;
            }
            if (_rightHoldValue >= 1 && !_calledRightHold)
            {
                OnRightHoldDurationReached.Invoke();
                _calledRightHold = true;
            }
            if (_middleHoldValue >= 1 && !_calledMiddleHold)
            {
                OnMiddleHoldDurationReached.Invoke();
                _calledMiddleHold = true;
            }

            if(_states.WasLeftReleasedThisFrame)
                _calledLeftHold = false;
            if (_states.WasRightReleasedThisFrame)
                _calledRightHold = false;
            if (_states.WasMiddleReleasedThisFrame)
                _calledMiddleHold = false;
        }

        void OnValidate()
        {
            _masterScript = FindFirstObjectByType<GUI_Extensions_Master>();

            if (_masterScript == null && CheckIfTryingToCallMaster())
            {
                Debug.LogWarning("Utility Button: No master script in scene");
            }

            if (!RightClickSelects)
                FirstRightClickSelects = false;

            if (!MiddleClickSelects)
                FirstMiddleClickSelects = false;            
        }

        private void Reset()
        {
            _masterScript = FindFirstObjectByType<GUI_Extensions_Master>();

            if (_masterScript == null)
            {
                LeftMouseButton.CustomDoubleClickInterval = 0.35f;
                LeftMouseButton.CustomHoldDuration = 0.8f;
                RightMouseButton.CustomDoubleClickInterval = 0.35f;
                RightMouseButton.CustomHoldDuration = 0.8f;
                MiddleMouseButton.CustomDoubleClickInterval = 0.35f;
                MiddleMouseButton.CustomHoldDuration = 0.8f;
            }
        }

        bool CheckIfTryingToCallMaster()
        {
            bool isTrying = false;

            if(LeftMouseButton.CallClickOnMaster != MasterEventCategory.None) isTrying = true;
            if(LeftMouseButton.CallDoubleClickOnMaster != MasterEventCategory.None) isTrying = true;
            if(LeftMouseButton.CallHoldOnMaster != MasterEventCategory.None) isTrying = true;

            if (RightMouseButton.CallClickOnMaster != MasterEventCategory.None) isTrying = true;
            if (RightMouseButton.CallDoubleClickOnMaster != MasterEventCategory.None) isTrying = true;
            if (RightMouseButton.CallHoldOnMaster != MasterEventCategory.None) isTrying = true;

            if (MiddleMouseButton.CallClickOnMaster != MasterEventCategory.None) isTrying = true;
            if (MiddleMouseButton.CallDoubleClickOnMaster != MasterEventCategory.None) isTrying = true;
            if (MiddleMouseButton.CallHoldOnMaster != MasterEventCategory.None) isTrying = true;

            return isTrying;
        }
    }
}