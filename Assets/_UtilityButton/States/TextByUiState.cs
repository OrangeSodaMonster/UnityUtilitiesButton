using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

namespace GUI_Extensions
{
    [Serializable]
    public class StatesTexts
    {
        public string Highlighted = "";
        public string Pressed = "";
        public string RightPressed = "";
        public string MiddlePressed = "";
        public string Selected = "";
        public string Disabled = "";
    }

    public class TextByUiState : UiState
    {
        [Space]
        public List<TextMeshProUGUI> Targets = new();

        [Space]
        [SerializeField] StatesTexts texts = new();

        List<string> _targetsOriginalTexts = new();

        public void SetTexts(StatesTexts newTexts)
        {
            texts = newTexts;
        }
        public StatesTexts GetTexts() { return texts; }

        protected override void Start()
        {
            base.Start();

            for (int i = 0; i < Targets.Count; i++)
            {
                _targetsOriginalTexts.Add(Targets[i].text);
            }
        }
        protected override void OnNormal()
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                if(Targets[i] == null) continue;
                Targets[i].text = _targetsOriginalTexts[i];
            }
        }
        protected override void OnHighlight()
        {
            SetText(texts.Highlighted);
        }
        protected override void OnPress()
        {
            SetText(texts.Pressed);
        }
        protected override void OnRightPress()
        {
            SetText(texts.RightPressed);
        }
        protected override void OnMiddlePress()
        {
            SetText(texts.MiddlePressed);
        }
        protected override void OnSelected()
        {
            SetText(texts.Selected);
        }
        protected override void OnDisabled()
        {
            SetText(texts.Disabled);
        }

        void SetText(string text)
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i] == null) continue;
                Targets[i].text = text;
            }
        }
        
        private void Reset()
        {   
            TextMeshProUGUI text = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                Targets.Add(text);

                texts.Highlighted = text.text;
                texts.Pressed = text.text;
                texts.RightPressed = text.text;
                texts.MiddlePressed = text.text;
                texts.Selected = text.text;
                texts.Disabled = text.text;
            }
        }
    }
}