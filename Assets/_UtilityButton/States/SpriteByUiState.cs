using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GUI_Extensions{
    [Serializable]
    public class StatesSprites
    {
        public Sprite Highlighted;
        public Sprite Pressed;
        public Sprite RightPressed;
        public Sprite MiddlePressed;
        public Sprite Selected;
        public Sprite Disabled;
    }

    public class SpriteByUiState : UiState
    {
        [Space]
        public List<Image> Targets = new();

        [Space]
        [SerializeField] StatesSprites sprites;

        List<Sprite> _targetsOriginalSprites = new();

        public void SetSprites(StatesSprites newSprites)
        {
            sprites = newSprites;
        }
        public StatesSprites GetSprites() { return sprites; }

        protected override void Start()
        {
            base.Start();

            for (int i = 0; i < Targets.Count; i++)
            {
                _targetsOriginalSprites.Add(Targets[i].sprite);
            }
        }
        protected override void OnNormal()
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                Targets[i].sprite = _targetsOriginalSprites[i];
            }
        }
        protected override void OnHighlight()
        {
            SetSprite(sprites.Highlighted);
        }
        protected override void OnPress()
        {
            SetSprite(sprites.Pressed);
        }
        protected override void OnRightPress()
        {
            SetSprite(sprites.RightPressed);
        }
        protected override void OnMiddlePress()
        {
            SetSprite(sprites.MiddlePressed);
        }
        protected override void OnSelected()
        {
            SetSprite(sprites.Selected);
        }
        protected override void OnDisabled()
        {
            SetSprite(sprites.Disabled);
        }

        void SetSprite(Sprite sprite)
        {
            for (int i = 0; i < Targets.Count; i++)
            {
                if(Targets[i] == null || sprite == null) continue;
                Targets[i].sprite = sprite;
            }
        }

        private void Reset()
        {
            Image image = gameObject.GetComponentInChildren<Image>();
            if (image != null)
            {
                Targets.Add(image);
            }
            
        }
    }
}