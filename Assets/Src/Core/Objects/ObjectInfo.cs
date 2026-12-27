namespace Src.Core.Objects
{
    using Core.Objects;
    using UnityEngine;

    public class ObjectInfo : MonoBehaviour, ITObject
    {
        [SerializeField] private ObjectData _objectType;
        [SerializeField] private GameObject _interfaceObject;
        private IObject _object = null;

        public void Delete()
        {
            //Administrative Action! Leave it blank for now!
        }

        private void Awake()
        {
            _object = _interfaceObject.GetComponent<IObject>();
        }

        public IObject GetObject()
        {
            if (_object == null)
            {
                Debug.LogAssertion($"ObjectInfo: Object {_objectType.name} is null. Please assign an object in the inspector.");
                return null;
            }
            return _object;
        }

        public ObjectData GetObjectData()
        {
            return _objectType;
        }
    }

}
