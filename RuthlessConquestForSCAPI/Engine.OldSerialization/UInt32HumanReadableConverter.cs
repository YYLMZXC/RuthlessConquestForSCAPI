using System;
using System.Globalization;

namespace Engine.OldSerialization {
    [HumanReadableConverter(typeof(uint))]
    public class UInt32HumanReadableConverter : IHumanReadableConverter {
        public string ConvertToString(object value) => ((uint)value).ToString(CultureInfo.InvariantCulture);

        public object ConvertFromString(Type type, string data) => uint.Parse(data, CultureInfo.InvariantCulture);
    }
}