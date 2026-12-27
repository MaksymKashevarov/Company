namespace Src.Core.Objects
{
    using UnityEngine;

    public class Apple : MonoBehaviour, IObject
    {
        public void AskDelete()
        {
            // Method that is marked as Interface Action meaning that he is included in payload as an action that can be performed on the object. This method should be called when the object is to be deleted.
        }

        public GameObject GetGameObject()
        {
            return this.gameObject;
        }

        public void ReturnActionsPayload()
        {
            // the method should return Json or any other type of payload that will be used to perform actions on the object
        }
    }

}