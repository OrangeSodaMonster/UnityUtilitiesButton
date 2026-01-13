using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GUI_Extensions
{
    [RequireComponent(typeof(Selectable))]
    public class DisabledElementEvents : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler
    {
        public MouseButtons MouseButtons = MouseButtons.Left;
        [Space]
        public MasterEventCategory CallDisabledClickOnMaster = MasterEventCategory.None;
        public UnityEvent OnClickOnDisabledButton = new();
        public bool CallEventsOnHover = false;
        public MasterEventCategory CallDisabledHoverOnMaster = MasterEventCategory.None;
        public UnityEvent OnHoverOverDisabledButton = new();

        Selectable selectable;
        GUI_Extensions_Master master;

        private void Start()
        {
            selectable = GetComponent<Selectable>();
            master = GetComponent<GUI_Extensions_Master>();
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                LeftDown();
            else if (eventData.button == PointerEventData.InputButton.Right)
                RightDown();
            else if (eventData.button == PointerEventData.InputButton.Middle)
                MiddleDown();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            OnHoverEnter();
        }

        void LeftDown()
        {
            if (selectable.interactable) return;
            if (!MouseButtons.HasFlag(MouseButtons.Left)) return;
                
            CallClick();
        }
        void RightDown()
        {
            if (selectable.interactable) return;
            if (!MouseButtons.HasFlag(MouseButtons.Right)) return;

            CallClick();
        }
        void MiddleDown()
        {
            if (selectable.interactable) return;
            if (!MouseButtons.HasFlag(MouseButtons.Middle)) return;

            CallClick();
        }

        void CallClick()
        {
            OnClickOnDisabledButton.Invoke();

            if (master != null && CallDisabledClickOnMaster != MasterEventCategory.None)
                master.CallClickDisabledEvents(CallDisabledClickOnMaster);
        }

        void OnHoverEnter()
        {
            if (CallEventsOnHover && !selectable.interactable)
                OnHoverOverDisabledButton.Invoke();

            if (master != null && CallDisabledHoverOnMaster != MasterEventCategory.None)
                master.CallClickDisabledEvents(CallDisabledHoverOnMaster);
        }        
    }
}