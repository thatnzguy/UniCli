using UnityEngine;

namespace UniCli.Server.Editor
{
    // Unity 6000.5 turns the implicit EntityId->int conversion into a compile
    // error (CS0619). Responses keep int instance ids so the JSON wire format
    // stays compatible with the unicli CLI.
    internal static class EntityIdCompat
    {
        public static int ToInstanceId(this EntityId entityId)
        {
            return unchecked((int)EntityId.ToULong(entityId));
        }
    }
}
