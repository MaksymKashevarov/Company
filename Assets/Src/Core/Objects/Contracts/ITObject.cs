using UnityEngine;

namespace Src.Core.Objects
{
    public interface ITObject
    {
        ObjectData GetObjectData();
        IObject GetObject();
        void Delete();
    }
}
