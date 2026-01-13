using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace GUI_Extensions
{
    [Serializable]
    public class StatesEvents
    {
        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallNormalizeOnMaster = MasterEventCategory.None;
        public UnityEvent OnNormalize = new();

        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallHighlightOnMaster = MasterEventCategory.None;
        public UnityEvent OnHighlight = new();

        public UnityEvent OnPress = new();

        public UnityEvent OnRightPress = new();

        public UnityEvent OnMiddlePress = new();

        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallSelectOnMaster = MasterEventCategory.None;
        public UnityEvent OnSelect = new();

        [Tooltip("What type of events in the Master Script should be called")]
        public MasterEventCategory CallDisabledOnMaster = MasterEventCategory.None;
        public UnityEvent OnDisable = new();        
    }

    public class EventByUiState : UiState
    {
        [Space]
        [SerializeField] bool callSelectOnlyWhenWasNotSelected = true;
        [Space]
        public StatesEvents StateEvents = new();

        GUI_Extensions_Master _master;
        bool _calledOnSelect = false;
        bool _canCallEvents;

        // editor
        public void SetCallSelectedInFrame(bool callOnlyInFrame)
        {
            callSelectOnlyWhenWasNotSelected = callOnlyInFrame;
        }
        public bool GetCallSelectedInFrame()
        {
            return callSelectOnlyWhenWasNotSelected;
        }

        protected override void Start()
        {
            base.Start();

            _pointerState.OnDeselect.AddListener(ResetCalledOnSelect);
            _master = FindAnyObjectByType<GUI_Extensions_Master>();

            StartCoroutine(enableStateCallRoutine());

            IEnumerator enableStateCallRoutine()
            {
                yield return null;

                _canCallEvents = true;
            }
        }

        protected override void OnNormal()
        {
            if (!_canCallEvents) return;

            StateEvents.OnNormalize.Invoke();
            if (StateEvents.CallNormalizeOnMaster != MasterEventCategory.None)
            {
                if (_master != null)
                    _master.CallStateEvent(PickState(), StateEvents.CallNormalizeOnMaster);
                else
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
                    
            }
        }

        protected override void OnHighlight()
        {
            if (!_canCallEvents) return;

            StateEvents.OnHighlight.Invoke();
            if (StateEvents.CallHighlightOnMaster != MasterEventCategory.None)
            {
                if (_master != null)
                    _master.CallStateEvent(PickState(), StateEvents.CallHighlightOnMaster);
                else
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
            }
        }

        protected override void OnPress()
        {
            if (!_canCallEvents) return;

            StateEvents.OnPress.Invoke();
        }

        protected override void OnRightPress()
        {
            if (!_canCallEvents) return;

            StateEvents.OnRightPress.Invoke();
        }

        protected override void OnMiddlePress()
        {
            if (!_canCallEvents) return;

            StateEvents.OnMiddlePress.Invoke();
        }

        protected override void OnSelected()
        {
            if (!_canCallEvents) return;

            if (callSelectOnlyWhenWasNotSelected && _calledOnSelect) return;
            _calledOnSelect = true;

            StateEvents.OnSelect.Invoke();
            if (StateEvents.CallSelectOnMaster != MasterEventCategory.None)
            {          
                if (_master != null)
                    _master.CallStateEvent(PickState(), StateEvents.CallSelectOnMaster);
                else
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
            }
        }

        protected override void OnDisabled()
        {
            if (!_canCallEvents) return;

            StateEvents.OnDisable.Invoke();
            if (StateEvents.CallDisabledOnMaster != MasterEventCategory.None)
            {
                if (_master != null)
                    _master.CallStateEvent(PickState(), StateEvents.CallDisabledOnMaster);
                else
                    Debug.LogWarning($"No {nameof(GUI_Extensions_Master)} in scene, can't call event on master");
            }            
        }

        void ResetCalledOnSelect()
        {
            _calledOnSelect = false;
        }

        private void OnValidate()
        {
            GUI_Extensions_Master _masterScript = FindFirstObjectByType<GUI_Extensions_Master>();

            if (_masterScript == null && CheckIfTryingToCallMaster())
            {
                Debug.LogWarning("Utility Button: No master script in scene");
            }

            bool CheckIfTryingToCallMaster()
            {
                bool isTrying = false;

                if (StateEvents.CallNormalizeOnMaster != MasterEventCategory.None) isTrying = true;
                if (StateEvents.CallHighlightOnMaster != MasterEventCategory.None) isTrying = true;
                if (StateEvents.CallSelectOnMaster != MasterEventCategory.None) isTrying = true;
                if (StateEvents.CallDisabledOnMaster != MasterEventCategory.None) isTrying = true;                

                return isTrying;
            }
        }
    }
}