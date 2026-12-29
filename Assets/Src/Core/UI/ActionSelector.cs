namespace Src.Core.UI
{
    using Src.Core.Objects;
    using System.Collections.Generic;
    using UnityEngine;

    public class ActionSelector : MonoBehaviour
    {
        [SerializeField] private ActionComponent _actionComponent;
        private List<ActionComponent> _actions = new List<ActionComponent>();

        public bool RequestActionBuild(List<ObjectAction> actions)
        {
            _resetActions();
            if (actions == null)
                return false;

            foreach (ObjectAction action in actions)
            {
                if (action.Execute != null)
                    _buildAction(action);
            }

            return _actions.Count > 0;
        }

        public void RequestActionsReset()
        {
            _resetActions();
        }


        private void _buildAction(ObjectAction action)
        {
            ActionComponent component = Instantiate( _actionComponent, this.transform);
            ButtonData data = component.GetButtonData();
            data.SetText(action.Name);
            data.BindAction(action.Execute);
            _actions.Add(component);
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

