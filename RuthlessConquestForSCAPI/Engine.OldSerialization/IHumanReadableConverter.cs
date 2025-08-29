using System;

namespace Engine.OldSerialization {
    public interface IHumanReadableConverter {
        string ConvertToString(object value);

        object ConvertFromString(Type type, string data);
    }
}