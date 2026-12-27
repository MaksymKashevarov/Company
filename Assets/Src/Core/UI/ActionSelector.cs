namespace Src.Core.UI
{
    using Src.Core.Objects;
    using System.Collections.Generic;
    using UnityEngine;

    public class ActionSelector : MonoBehaviour
    {
        [SerializeField] private ActionComponent _actionComponent;
        private List<ActionComponent> _actions = new List<ActionComponent>();

        public void RequestActionBuild(ITObject tObject)
        {
            _resetActions();
            ObjectData data = tObject.GetObjectData();
            if (data == null)
            {
                return;
            }
            if (!data.IsPersistent())
            {
                ActionComponent actionComponent = _buildAction("Delete");
            }

            //the method might be reimplemented because maybe giving the payload of actions is more usefull for emergent actions meaning that actions will appear accordingly to payload, if action is missing or = null this means that this action for this object is disabled

        }
        public void RequestActionsReset()
        {
            _resetActions();
        }


        private ActionComponent _buildAction(string buttonText)
        {
            ActionComponent component = Instantiate( _actionComponent, this.transform);
            ButtonData data = component.GetButtonData();
            data.SetText(buttonText);
            _actions.Add(component);
            return component;
        }

        private void _resetActions()
        {
            foreach (ActionComponent action in _actions)
            {
                Destroy(action.gameObject);

            }
            _actions.Clear();
        }

    }

}

