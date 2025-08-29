using System;

namespace Engine.OldSerialization {
    [AttributeUsage(AttributeTargets.Class)]
    public class HumanReadableConverterAttribute : Attribute {
        public Type Type;

        public HumanReadableConverterAttribute(Type type) => Type = type;
    }
}