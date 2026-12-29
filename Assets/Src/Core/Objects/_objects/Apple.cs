namespace Src.Core.Objects
{
    using System.Collections.Generic;
    using UnityEngine;

    public class Apple : MonoBehaviour, IObject
    {
        public void AskDelete()
        {
            // Method that is marked as Interface Action meaning that he is included in payload as an action that can be performed on the object. This method should be called when the object is to be deleted.
            Destroy(this.gameObject);
        }

        public GameObject GetGameObject()
        {
            return this.gameObject;
        }

        public List<ObjectAction> ReturnActionsPayload()
        {
            return new List<ObjectAction>
            {
                new ObjectAction { Name = "Delete", Execute = AskDelete }
            };
        }
    }

}