using System.Collections.Generic;
using UnityEngine;

namespace Src.Core.Objects
{
    //Main task of this class is the separation of the responsibilites dividing Iobject and ItObject gives us game/Administrative actions as in Microsoft System
    public interface IObject
    {
        GameObject GetGameObject();
        List<ObjectAction> ReturnActionsPayload();
    }
}